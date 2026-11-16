"""Logika bersama: akses kuisioner, penyusunan kuesioner, agregasi hasil + fuzzy."""
from statistics import fmean

from sqlalchemy import func, select
from sqlalchemy.orm import Session

from .fuzzy.edom_config import KOMPETENSI, LABELS, hitung_fuzzy
from .models import Evaluasi, Jawaban, Kompetensi, Kuesioner, Pengaturan, Penugasan, Pertanyaan

AKSES_KEY = "kuisioner_open"
SKALA = [
    {"nilai": 1, "label": "Sangat Kurang"},
    {"nilai": 2, "label": "Kurang"},
    {"nilai": 3, "label": "Cukup"},
    {"nilai": 4, "label": "Baik"},
    {"nilai": 5, "label": "Sangat Baik"},
]


# ---------- akses global (ModSession.IsKuisionerOpen) ----------
def akses_terbuka(db: Session) -> bool:
    row = db.get(Pengaturan, AKSES_KEY)
    return row is None or row.value == "true"


def set_akses(db: Session, terbuka: bool) -> None:
    row = db.get(Pengaturan, AKSES_KEY)
    if row is None:
        db.add(Pengaturan(key=AKSES_KEY, value="true" if terbuka else "false"))
    else:
        row.value = "true" if terbuka else "false"
    db.commit()


# ---------- kuesioner ----------
def kuesioner_terkunci(db: Session, kid: int) -> bool:
    return (db.scalar(select(func.count(Evaluasi.id)).where(Evaluasi.kuesioner_id == kid)) or 0) > 0


def kuesioner_aktif(db: Session, semester: str) -> Kuesioner | None:
    return db.scalar(select(Kuesioner).where(Kuesioner.semester == semester, Kuesioner.status == "aktif"))


def pertanyaan_urut(db: Session, kid: int) -> list[Pertanyaan]:
    stmt = (
        select(Pertanyaan)
        .join(Kompetensi, Kompetensi.id == Pertanyaan.kompetensi_id)
        .where(Pertanyaan.kuesioner_id == kid)
        .order_by(Kompetensi.urutan, Pertanyaan.urutan, Pertanyaan.id)
    )
    return list(db.scalars(stmt))


def kompetensi_kosong(db: Session, kid: int) -> list[str]:
    """Kode kompetensi yang belum punya pertanyaan di kuesioner ini."""
    ada = {p.kompetensi.kode for p in pertanyaan_urut(db, kid)}
    return [k for k in KOMPETENSI if k not in ada]


def susun_kuesioner(db: Session, k: Kuesioner) -> dict:
    komps = list(db.scalars(select(Kompetensi).order_by(Kompetensi.urutan)))
    grup: dict[int, list[dict]] = {c.id: [] for c in komps}
    nomor = 0
    for p in pertanyaan_urut(db, k.id):
        nomor += 1
        grup[p.kompetensi_id].append({"id": p.id, "nomor": nomor, "urutan": p.urutan, "teks": p.teks})
    return {
        "id": k.id,
        "semester": k.semester,
        "nama": k.nama,
        "status": k.status,
        "terkunci": kuesioner_terkunci(db, k.id),
        "jumlah_pertanyaan": nomor,
        "kompetensi": [{"kode": c.kode, "nama": c.nama, "pertanyaan": grup[c.id]} for c in komps],
    }


def penugasan_out(p: Penugasan) -> dict:
    return {
        "id": p.id,
        "kelas": p.kelas,
        "id_dosen": p.id_dosen,
        "nama_dosen": p.nama_dosen,
        "matkul": p.matkul,
        "semester": p.semester,
        "total_mhs": p.total_mhs,
    }


# ---------- hasil ----------
def kumpulkan(db: Session, penugasan_ids: list[int]) -> dict[int, dict[int, dict[str, list[int]]]]:
    """{penugasan_id: {evaluasi_id: {kode_kompetensi: [nilai, ...]}}}"""
    out: dict[int, dict[int, dict[str, list[int]]]] = {pid: {} for pid in penugasan_ids}
    if not penugasan_ids:
        return out
    stmt = (
        select(Evaluasi.penugasan_id, Jawaban.evaluasi_id, Kompetensi.kode, Jawaban.nilai)
        .join(Jawaban, Jawaban.evaluasi_id == Evaluasi.id)
        .join(Pertanyaan, Pertanyaan.id == Jawaban.pertanyaan_id)
        .join(Kompetensi, Kompetensi.id == Pertanyaan.kompetensi_id)
        .where(Evaluasi.penugasan_id.in_(penugasan_ids))
    )
    for pid, eid, kode, nilai in db.execute(stmt):
        out[pid].setdefault(eid, {}).setdefault(kode, []).append(nilai)
    return out


def ringkas(per_eval: dict[int, dict[str, list[int]]]) -> dict:
    """Ringkas sekumpulan evaluasi (tiap responden berbobot sama).

    1. rata-rata per kompetensi per responden
    2. rata-rata antar responden per kompetensi  -> input fuzzy kelompok
    3. inferensi Mamdani -> skor_fuzzy + klaster
    Setiap responden juga diinferensi sendiri untuk distribusi klaster.
    """
    distribusi = {l: 0 for l in LABELS}
    if not per_eval:
        return {
            "jumlah_responden": 0,
            "rata_kompetensi": None,
            "rata_total": None,
            "fuzzy": None,
            "distribusi_klaster": distribusi,
        }
    eval_means = {eid: {k: fmean(v) for k, v in d.items()} for eid, d in per_eval.items()}
    rata: dict[str, float] = {}
    for k in KOMPETENSI:
        vals = [m[k] for m in eval_means.values() if k in m]
        if vals:
            rata[k] = fmean(vals)
    lengkap = len(rata) == len(KOMPETENSI)
    for m in eval_means.values():
        if len(m) == len(KOMPETENSI):
            distribusi[hitung_fuzzy(m)["label"]] += 1
    return {
        "jumlah_responden": len(eval_means),
        "rata_kompetensi": {k: round(v, 2) for k, v in rata.items()},
        "rata_total": round(fmean(rata.values()), 2),  # rata-rata dari rata-rata kompetensi
        "fuzzy": hitung_fuzzy(rata) if lengkap else None,
        "distribusi_klaster": distribusi,
    }
