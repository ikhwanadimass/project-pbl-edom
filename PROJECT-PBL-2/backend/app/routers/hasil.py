from typing import Annotated

from fastapi import APIRouter, Depends, HTTPException, Query
from sqlalchemy import select
from sqlalchemy.orm import Session

from ..database import get_db
from ..models import Penugasan
from ..schemas import Semester
from ..security import require_admin, require_roles
from ..services import kumpulkan, penugasan_out, ringkas

router = APIRouter(prefix="/hasil", tags=["hasil"])

SemesterQ = Annotated[Semester, Query(description="contoh 2026/2027-Ganjil")]


def _baris(p: Penugasan, per_eval: dict) -> dict:
    r = ringkas(per_eval)
    return {
        **penugasan_out(p),
        "responden": f"{r['jumlah_responden']}/{p.total_mhs}",
        **r,
    }


@router.get("/penugasan/{pid}", summary="Hasil satu mata kuliah + kelas")
def hasil_penugasan(
    pid: int,
    db: Session = Depends(get_db),
    user: dict[str, str] = Depends(require_roles("admin", "dosen")),
):
    p = db.get(Penugasan, pid)
    if not p:
        raise HTTPException(404, "Penugasan tidak ditemukan")
    if user["role"] == "dosen" and p.id_dosen != user["username"]:
        raise HTTPException(403, "Dosen hanya dapat melihat penugasan miliknya")
    return _baris(p, kumpulkan(db, [pid])[pid])


@router.get("/dosen/{id_dosen}/semester", summary="Daftar semester yang punya data untuk dosen ini")
def semester_dosen(
    id_dosen: str,
    db: Session = Depends(get_db),
    user: dict[str, str] = Depends(require_roles("admin", "dosen")),
):
    if user["role"] == "dosen" and id_dosen != user["username"]:
        raise HTTPException(403, "Dosen hanya dapat melihat data sendiri")
    rows = db.scalars(select(Penugasan.semester).where(Penugasan.id_dosen == id_dosen).distinct())
    return sorted(rows, reverse=True)


@router.get("/dosen/{id_dosen}", summary="Rekap dosen: skor per kompetensi, klaster fuzzy, rincian per matkul")
def hasil_dosen(
    id_dosen: str,
    semester: SemesterQ,
    db: Session = Depends(get_db),
    user: dict[str, str] = Depends(require_roles("admin", "dosen")),
):
    if user["role"] == "dosen" and id_dosen != user["username"]:
        raise HTTPException(403, "Dosen hanya dapat melihat data sendiri")
    daftar = list(
        db.scalars(
            select(Penugasan)
            .where(Penugasan.id_dosen == id_dosen, Penugasan.semester == semester)
            .order_by(Penugasan.matkul, Penugasan.kelas)
        )
    )
    if not daftar:
        raise HTTPException(404, "Tidak ada penugasan untuk dosen dan semester tersebut")
    data = kumpulkan(db, [p.id for p in daftar])
    pooled: dict[int, dict[str, list[int]]] = {}
    for per_eval in data.values():  # id evaluasi unik secara global
        pooled.update(per_eval)
    # Hanya agregat; NIM mahasiswa tidak pernah dikembalikan ke dosen.
    return {
        "id_dosen": id_dosen,
        "nama_dosen": daftar[0].nama_dosen,
        "semester": semester,
        "ringkasan": ringkas(pooled),
        "per_matkul": [_baris(p, data[p.id]) for p in daftar],
    }


@router.get("/ringkasan", dependencies=[Depends(require_admin)], summary="[Admin] Hasil semua penugasan di satu semester")
def ringkasan_semester(semester: SemesterQ, db: Session = Depends(get_db)):
    daftar = list(db.scalars(select(Penugasan).where(Penugasan.semester == semester).order_by(Penugasan.kelas, Penugasan.matkul)))
    data = kumpulkan(db, [p.id for p in daftar])
    return [_baris(p, data[p.id]) for p in daftar]
