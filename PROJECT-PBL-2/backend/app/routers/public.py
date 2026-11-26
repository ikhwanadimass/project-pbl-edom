from typing import Annotated

from fastapi import APIRouter, Depends, HTTPException, Query
from sqlalchemy import select
from sqlalchemy.exc import IntegrityError
from sqlalchemy.orm import Session

from ..database import get_db
from ..models import Evaluasi, Jawaban, Mahasiswa, Penugasan, PeriodeEdom
from ..schemas import EvaluasiIn, Semester
from ..security import require_roles
from ..services import (
    SKALA,
    akses_terbuka,
    kuesioner_aktif,
    penugasan_out,
    pertanyaan_urut,
    susun_kuesioner,
)

router = APIRouter(tags=["mahasiswa"])


def _get_penugasan(db: Session, pid: int) -> Penugasan:
    p = db.get(Penugasan, pid)
    if not p:
        raise HTTPException(404, "Penugasan tidak ditemukan")
    return p


@router.get("/akses", summary="Status buka/tutup pengisian kuisioner")
def status_akses(db: Session = Depends(get_db)):
    return {"terbuka": akses_terbuka(db)}


@router.get("/periode", summary="Daftar periode EDOM (semester & jadwal pengisian)")
def daftar_periode(db: Session = Depends(get_db)):
    rows = db.scalars(
        select(PeriodeEdom).order_by(PeriodeEdom.is_active.desc(), PeriodeEdom.tanggal_mulai.desc())
    )
    return [
        {
            "id": p.id,
            "semester": p.semester,
            "label": p.label,
            "tanggal_mulai": p.tanggal_mulai.isoformat(),
            "tanggal_selesai": p.tanggal_selesai.isoformat(),
            "is_active": p.is_active,
        }
        for p in rows
    ]


@router.get("/penugasan", summary="Daftar mata kuliah/dosen yang dievaluasi")
def daftar_penugasan(
    semester: Annotated[Semester | None, Query(description="contoh 2026/2027-Ganjil")] = None,
    kelas: str | None = None,
    id_dosen: str | None = None,
    nim: Annotated[str | None, Query(description="Bila diisi, tiap item memuat sudah_mengisi")] = None,
    db: Session = Depends(get_db),
):
    stmt = select(Penugasan).order_by(Penugasan.matkul)
    if nim:
        mhs = db.scalar(select(Mahasiswa).where(Mahasiswa.nim == nim))
        if mhs is None or mhs.kelas is None:
            return []
        stmt = stmt.where(Penugasan.kelas == mhs.kelas.kode)
    if semester:
        stmt = stmt.where(Penugasan.semester == semester)
    if kelas:
        stmt = stmt.where(Penugasan.kelas == kelas)
    if id_dosen:
        stmt = stmt.where(Penugasan.id_dosen == id_dosen)
    sudah = set(db.scalars(select(Evaluasi.penugasan_id).where(Evaluasi.nim == nim))) if nim else set()
    out = []
    for p in db.scalars(stmt):
        item = penugasan_out(p)
        if nim:
            item["sudah_mengisi"] = p.id in sudah
        out.append(item)
    return out


@router.get("/penugasan/{pid}/kuesioner", summary="Pertanyaan yang harus diisi (kuesioner aktif semester itu)")
def kuesioner_untuk_diisi(pid: int, db: Session = Depends(get_db)):
    p = _get_penugasan(db, pid)
    k = kuesioner_aktif(db, p.semester)
    if not k:
        raise HTTPException(409, f"Belum ada kuesioner aktif untuk semester {p.semester}")
    data = susun_kuesioner(db, k)
    data.pop("terkunci", None)
    return {"penugasan": penugasan_out(p), "skala": SKALA, "kuesioner": data}


@router.post("/penugasan/{pid}/evaluasi", status_code=201, summary="Kirim hasil pengisian satu mahasiswa")
def kirim_evaluasi(
    pid: int,
    body: EvaluasiIn,
    db: Session = Depends(get_db),
    user: dict[str, str] = Depends(require_roles("mahasiswa")),
):
    p = _get_penugasan(db, pid)
    if not akses_terbuka(db):
        raise HTTPException(403, "Pengisian kuisioner sedang ditutup oleh admin")
    k = kuesioner_aktif(db, p.semester)
    if not k:
        raise HTTPException(409, f"Belum ada kuesioner aktif untuk semester {p.semester}")
    if db.scalar(select(Evaluasi.id).where(Evaluasi.penugasan_id == pid, Evaluasi.nim == body.nim)):
        raise HTTPException(409, "Mahasiswa ini sudah mengisi evaluasi untuk penugasan tersebut")

    ids = [j.pertanyaan_id for j in body.jawaban]
    if len(set(ids)) != len(ids):
        raise HTTPException(422, "Ada pertanyaan yang dijawab lebih dari sekali")
    daftar = pertanyaan_urut(db, k.id)
    nomor = {q.id: i for i, q in enumerate(daftar, start=1)}
    belum = sorted(nomor[i] for i in set(nomor) - set(ids))
    asing = sorted(set(ids) - set(nomor))
    if belum or asing:
        raise HTTPException(
            422,
            {
                "pesan": "Jawaban harus lengkap dan sesuai kuesioner aktif",
                "belum_dijawab_nomor": belum,
                "pertanyaan_id_tidak_dikenal": asing,
            },
        )

    ev = Evaluasi(
        penugasan_id=pid,
        kuesioner_id=k.id,
        nim=body.nim,
        saran=(body.saran or "").strip() or None,
        jawaban=[Jawaban(pertanyaan_id=j.pertanyaan_id, nilai=j.nilai) for j in body.jawaban],
    )
    db.add(ev)
    try:
        db.commit()
    except IntegrityError:  # dua pengiriman bersamaan
        db.rollback()
        raise HTTPException(409, "Mahasiswa ini sudah mengisi evaluasi untuk penugasan tersebut")
    return {"evaluasi_id": ev.id, "penugasan_id": pid, "nim": body.nim, "jumlah_jawaban": len(ev.jawaban)}


@router.get("/penugasan/{pid}/evaluasi/{nim}", summary="Lihat kembali jawaban sendiri (Lihat Review)")
def lihat_review(
    pid: int,
    nim: str,
    db: Session = Depends(get_db),
    user: dict[str, str] = Depends(require_roles("mahasiswa")),
):
    _get_penugasan(db, pid)
    ev = db.scalar(select(Evaluasi).where(Evaluasi.penugasan_id == pid, Evaluasi.nim == nim))
    if not ev:
        raise HTTPException(404, "Belum ada evaluasi dari mahasiswa ini")
    nilai = {j.pertanyaan_id: j.nilai for j in ev.jawaban}
    return {
        "evaluasi_id": ev.id,
        "saran": ev.saran,
        "dikirim": ev.created_at.isoformat(),
        "skala": SKALA,
        "jawaban": [
            {"nomor": i, "kompetensi": q.kompetensi.kode, "teks": q.teks, "nilai": nilai.get(q.id)}
            for i, q in enumerate(pertanyaan_urut(db, ev.kuesioner_id), start=1)
        ],
    }
