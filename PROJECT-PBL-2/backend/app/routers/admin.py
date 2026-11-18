from typing import Annotated
from fastapi import APIRouter, Depends, HTTPException, Query
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from ..database import get_db
from ..models import Evaluasi, Kompetensi, Kuesioner, Penugasan, Pertanyaan
from ..schemas import AksesIn, KuesionerCreate, PenugasanIn, PertanyaanIn, PertanyaanUpdate, Semester
from ..security import require_admin
from ..services import (
    kompetensi_kosong,
    kuesioner_terkunci,
    penugasan_out,
    pertanyaan_urut,
    set_akses,
    susun_kuesioner,
)

router = APIRouter(prefix="/admin", tags=["admin"], dependencies=[Depends(require_admin)])

_TERKUNCI = (
    "Kuesioner ini sudah memiliki responden sehingga tidak boleh diubah "
    "(hasil lama bisa jadi tidak konsisten). Duplikat ke kuesioner baru."
)


def _get_k(db: Session, kid: int) -> Kuesioner:
    k = db.get(Kuesioner, kid)
    if not k:
        raise HTTPException(404, "Kuesioner tidak ditemukan")
    return k


def _komp(db: Session, kode: str) -> Kompetensi:
    c = db.scalar(select(Kompetensi).where(Kompetensi.kode == kode))
    if not c:
        raise HTTPException(422, f"Kompetensi '{kode}' tidak ada")
    return c


def _cek_cakupan(db: Session, k: Kuesioner) -> None:
    """Kuesioner aktif wajib punya >=1 pertanyaan di tiap kompetensi (input fuzzy lengkap)."""
    kosong = kompetensi_kosong(db, k.id)
    if k.status == "aktif" and kosong:
        db.rollback()
        raise HTTPException(409, f"Kuesioner aktif harus punya pertanyaan di setiap kompetensi; kosong: {kosong}")


# ---------- kuesioner ----------
@router.get("/kuesioner", summary="Daftar kuesioner (opsional filter semester)")
def daftar_kuesioner(semester: str | None = None, db: Session = Depends(get_db)):
    stmt = select(Kuesioner).order_by(Kuesioner.semester.desc(), Kuesioner.id.desc())
    if semester:
        stmt = stmt.where(Kuesioner.semester == semester.replace(" ", ""))
    out = []
    for k in db.scalars(stmt):
        n = db.scalar(select(func.count(Pertanyaan.id)).where(Pertanyaan.kuesioner_id == k.id))
        out.append(
            {
                "id": k.id,
                "semester": k.semester,
                "nama": k.nama,
                "status": k.status,
                "terkunci": kuesioner_terkunci(db, k.id),
                "jumlah_pertanyaan": n,
            }
        )
    return out


@router.post("/kuesioner", status_code=201, summary="Buat kuesioner baru (kosong atau salinan)")
def buat_kuesioner(body: KuesionerCreate, db: Session = Depends(get_db)):
    k = Kuesioner(semester=body.semester, nama=body.nama or f"EDOM {body.semester}", status="draft")
    db.add(k)
    db.flush()
    if body.salin_dari_id is not None:
        src = _get_k(db, body.salin_dari_id)
        for p in pertanyaan_urut(db, src.id):
            db.add(Pertanyaan(kuesioner_id=k.id, kompetensi_id=p.kompetensi_id, urutan=p.urutan, teks=p.teks))
    db.commit()
    return susun_kuesioner(db, k)


@router.get("/kuesioner/{kid}")
def detail_kuesioner(kid: int, db: Session = Depends(get_db)):
    return susun_kuesioner(db, _get_k(db, kid))


@router.delete("/kuesioner/{kid}", status_code=204)
def hapus_kuesioner(kid: int, db: Session = Depends(get_db)):
    k = _get_k(db, kid)
    if k.status == "aktif":
        raise HTTPException(409, "Kuesioner aktif tidak bisa dihapus; aktifkan kuesioner lain dulu")
    if kuesioner_terkunci(db, kid):
        raise HTTPException(409, _TERKUNCI)
    db.delete(k)
    db.commit()


@router.post("/kuesioner/{kid}/aktifkan", summary="Jadikan kuesioner aktif untuk semesternya")
def aktifkan(kid: int, db: Session = Depends(get_db)):
    k = _get_k(db, kid)
    kosong = kompetensi_kosong(db, kid)
    if kosong:
        raise HTTPException(409, f"Belum ada pertanyaan untuk kompetensi: {kosong}")
    lain = db.scalars(
        select(Kuesioner).where(Kuesioner.semester == k.semester, Kuesioner.status == "aktif", Kuesioner.id != k.id)
    )
    for o in lain:
        o.status = "arsip"
    k.status = "aktif"
    db.commit()
    return susun_kuesioner(db, k)


# ---------- pertanyaan ----------
@router.post("/kuesioner/{kid}/pertanyaan", status_code=201)
def tambah_pertanyaan(kid: int, body: PertanyaanIn, db: Session = Depends(get_db)):
    k = _get_k(db, kid)
    if kuesioner_terkunci(db, kid):
        raise HTTPException(409, _TERKUNCI)
    c = _komp(db, body.kompetensi_kode)
    urutan = body.urutan
    if urutan is None:
        mx = db.scalar(
            select(func.max(Pertanyaan.urutan)).where(
                Pertanyaan.kuesioner_id == kid, Pertanyaan.kompetensi_id == c.id
            )
        )
        urutan = (mx or 0) + 1
    p = Pertanyaan(kuesioner_id=kid, kompetensi_id=c.id, urutan=urutan, teks=body.teks.strip())
    db.add(p)
    db.commit()
    return {"id": p.id, "kompetensi": c.kode, "urutan": p.urutan, "teks": p.teks, "kuesioner_id": k.id}


@router.put("/pertanyaan/{pid}")
def ubah_pertanyaan(pid: int, body: PertanyaanUpdate, db: Session = Depends(get_db)):
    p = db.get(Pertanyaan, pid)
    if not p:
        raise HTTPException(404, "Pertanyaan tidak ditemukan")
    if kuesioner_terkunci(db, p.kuesioner_id):
        raise HTTPException(409, _TERKUNCI)
    sent = body.model_fields_set
    if "teks" in sent and body.teks is not None:
        p.teks = body.teks.strip()
    if "urutan" in sent and body.urutan is not None:
        p.urutan = body.urutan
    if "kompetensi_kode" in sent and body.kompetensi_kode is not None:
        p.kompetensi_id = _komp(db, body.kompetensi_kode).id
    db.flush()
    db.refresh(p)
    _cek_cakupan(db, db.get(Kuesioner, p.kuesioner_id))
    db.commit()
    return {"id": p.id, "kompetensi": p.kompetensi.kode, "urutan": p.urutan, "teks": p.teks}


@router.delete("/pertanyaan/{pid}", status_code=204)
def hapus_pertanyaan(pid: int, db: Session = Depends(get_db)):
    p = db.get(Pertanyaan, pid)
    if not p:
        raise HTTPException(404, "Pertanyaan tidak ditemukan")
    if kuesioner_terkunci(db, p.kuesioner_id):
        raise HTTPException(409, _TERKUNCI)
    k = db.get(Kuesioner, p.kuesioner_id)
    db.delete(p)
    db.flush()
    _cek_cakupan(db, k)
    db.commit()


# ---------- penugasan (paket EDOM) ----------
@router.get("/penugasan", summary="Daftar penugasan (paket EDOM)")
def daftar_penugasan_admin(
    semester: Annotated[Semester | None, Query(description="contoh 2026/2027-Ganjil")] = None,
    db: Session = Depends(get_db),
):
    stmt = select(Penugasan).order_by(Penugasan.semester.desc(), Penugasan.matkul)
    if semester:
        stmt = stmt.where(Penugasan.semester == semester)
    return [penugasan_out(p) for p in db.scalars(stmt)]


@router.post("/penugasan", status_code=201)
def buat_penugasan(body: PenugasanIn, db: Session = Depends(get_db)):
    ada = db.scalar(
        select(Penugasan.id).where(
            Penugasan.kelas == body.kelas,
            Penugasan.id_dosen == body.id_dosen,
            Penugasan.matkul == body.matkul,
            Penugasan.semester == body.semester,
        )
    )
    if ada:
        raise HTTPException(409, "Paket EDOM yang sama sudah ada")
    p = Penugasan(**body.model_dump())
    db.add(p)
    db.commit()
    return penugasan_out(p)


@router.delete("/penugasan/{pid}", status_code=204)
def hapus_penugasan(pid: int, db: Session = Depends(get_db)):
    p = db.get(Penugasan, pid)
    if not p:
        raise HTTPException(404, "Penugasan tidak ditemukan")
    if db.scalar(select(func.count(Evaluasi.id)).where(Evaluasi.penugasan_id == pid)):
        raise HTTPException(409, "Penugasan sudah memiliki responden dan tidak bisa dihapus")
    db.delete(p)
    db.commit()


# ---------- akses global ----------
@router.put("/akses", summary="Buka/tutup pengisian kuisioner (global)")
def ubah_akses(body: AksesIn, db: Session = Depends(get_db)):
    set_akses(db, body.terbuka)
    return {"terbuka": body.terbuka}
