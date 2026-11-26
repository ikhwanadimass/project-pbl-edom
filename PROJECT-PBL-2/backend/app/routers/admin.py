from typing import Annotated
from fastapi import APIRouter, Depends, HTTPException, Query
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from ..database import get_db
from ..models import Dosen, Evaluasi, Kelas, Kompetensi, Kuesioner, Mahasiswa, MataKuliah, Penugasan, PeriodeEdom, Pertanyaan, Prodi
from ..schemas import AksesIn, KuesionerCreate, PenugasanIn, PertanyaanIn, PertanyaanUpdate, Semester
from ..security import require_admin
from ..services import (
    akses_terbuka,
    kompetensi_kosong,
    kuesioner_terkunci,
    penugasan_out,
    pertanyaan_urut,
    ringkasan_dashboard_admin,
    riwayat_edom_admin,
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


# ---------- master data ----------
@router.get("/master", summary="Data master akademik & periode EDOM untuk form admin")
def master_data(db: Session = Depends(get_db)):
    prodi_rows = db.scalars(select(Prodi).order_by(Prodi.kode))
    prodi = [
        {"id": p.id, "kode": p.kode, "nama": p.nama, "jenjang": p.jenjang}
        for p in prodi_rows
    ]
    prodi_kode_by_id = {p["id"]: p["kode"] for p in prodi}

    kelas_stmt = (
        select(
            Kelas.id,
            Kelas.kode,
            Kelas.prodi_id,
            Kelas.semester_ke,
            func.count(Mahasiswa.id).label("jumlah_mahasiswa"),
        )
        .outerjoin(Mahasiswa, Mahasiswa.kelas_id == Kelas.id)
        .group_by(Kelas.id, Kelas.kode, Kelas.prodi_id, Kelas.semester_ke)
        .order_by(Kelas.kode)
    )
    kelas = [
        {
            "id": row.id,
            "kode": row.kode,
            "prodi_id": row.prodi_id,
            "prodi_kode": prodi_kode_by_id.get(row.prodi_id),
            "semester_ke": row.semester_ke,
            "jumlah_mahasiswa": row.jumlah_mahasiswa,
        }
        for row in db.execute(kelas_stmt)
    ]

    dosen_rows = db.scalars(select(Dosen).order_by(Dosen.nama))
    dosen = [
        {
            "id": d.id,
            "nip": d.nip,
            "nama": d.nama,
            "prodi_id": d.prodi_id,
            "prodi_kode": prodi_kode_by_id.get(d.prodi_id) if d.prodi_id is not None else None,
        }
        for d in dosen_rows
    ]

    mata_kuliah_rows = db.scalars(select(MataKuliah).order_by(MataKuliah.nama))
    mata_kuliah = [
        {"id": m.id, "kode": m.kode, "nama": m.nama, "sks": m.sks}
        for m in mata_kuliah_rows
    ]

    periode_rows = db.scalars(
        select(PeriodeEdom).order_by(PeriodeEdom.is_active.desc(), PeriodeEdom.tanggal_mulai.desc())
    )
    periode = [
        {
            "id": p.id,
            "semester": p.semester,
            "label": p.label,
            "tanggal_mulai": p.tanggal_mulai.isoformat(),
            "tanggal_selesai": p.tanggal_selesai.isoformat(),
            "is_active": p.is_active,
        }
        for p in periode_rows
    ]

    return {
        "prodi": prodi,
        "kelas": kelas,
        "dosen": dosen,
        "mata_kuliah": mata_kuliah,
        "periode": periode,
    }


# ---------- penugasan (paket EDOM) ----------
@router.get("/penugasan", summary="Daftar penugasan (paket EDOM)")
def daftar_penugasan_admin(
    semester: Annotated[Semester | None, Query(description="contoh 2026/2027-Ganjil")] = None,
    db: Session = Depends(get_db),
):
    stmt = select(Penugasan).order_by(Penugasan.semester.desc(), Penugasan.matkul)
    if semester:
        stmt = stmt.where(Penugasan.semester == semester)
    daftar = list(db.scalars(stmt))
    pids = [p.id for p in daftar]
    evaluasi_map: dict[int, int] = {}
    if pids:
        evaluasi_map = {
            pid: cnt
            for pid, cnt in db.execute(
                select(Evaluasi.penugasan_id, func.count(Evaluasi.id))
                .where(Evaluasi.penugasan_id.in_(pids))
                .group_by(Evaluasi.penugasan_id)
            )
        }
    terbuka = akses_terbuka(db)
    out = []
    for p in daftar:
        jml = evaluasi_map.get(p.id, 0)
        status = "Ditutup" if not terbuka else ("Selesai" if jml >= p.total_mhs else "Aktif")
        out.append(
            {
                **penugasan_out(p),
                "jumlah_evaluasi": jml,
                "progres_pengisian": f"{jml}/{p.total_mhs}",
                "status": status,
            }
        )
    return out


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

    total_mhs = body.total_mhs
    if total_mhs is None:
        kelas_row = db.scalar(select(Kelas).where(Kelas.kode == body.kelas))
        if not kelas_row:
            raise HTTPException(422, f"Kelas '{body.kelas}' tidak ditemukan")
        total_mhs = db.scalar(select(func.count(Mahasiswa.id)).where(Mahasiswa.kelas_id == kelas_row.id)) or 0
        if total_mhs < 1:
            raise HTTPException(422, f"Kelas '{body.kelas}' belum memiliki mahasiswa terdaftar")

    nama_dosen = body.nama_dosen
    if nama_dosen is None:
        dosen_row = db.scalar(select(Dosen).where(Dosen.nip == body.id_dosen))
        if not dosen_row:
            raise HTTPException(422, f"Dosen dengan NIP '{body.id_dosen}' tidak ditemukan")
        nama_dosen = dosen_row.nama

    p = Penugasan(
        kelas=body.kelas,
        id_dosen=body.id_dosen,
        nama_dosen=nama_dosen,
        matkul=body.matkul,
        semester=body.semester,
        total_mhs=total_mhs,
    )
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


# ---------- dashboard ----------
@router.get("/dashboard", summary="Ringkasan real-time dashboard admin")
def dashboard_admin(
    semester: Annotated[Semester | None, Query(description="Kosong = semester aktif")] = None,
    db: Session = Depends(get_db),
):
    return ringkasan_dashboard_admin(db, semester)


# ---------- riwayat ----------
@router.get("/riwayat", summary="Riwayat progres pengisian EDOM mahasiswa per semester")
def riwayat_admin(
    semester: Annotated[Semester | None, Query(description="Kosong = semester aktif")] = None,
    db: Session = Depends(get_db),
):
    return riwayat_edom_admin(db, semester)
