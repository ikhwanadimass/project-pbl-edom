"""Logika bersama: akses kuisioner, penyusunan kuesioner, agregasi hasil + fuzzy."""
from statistics import fmean

from sqlalchemy import func, select
from sqlalchemy.orm import Session

from .config import get_settings
from .fuzzy.edom_config import KOMPETENSI, LABELS, hitung_fuzzy
from .models import (
    Evaluasi,
    Jawaban,
    Kelas,
    Kompetensi,
    Kuesioner,
    Mahasiswa,
    Pengaturan,
    Penugasan,
    PeriodeEdom,
    Pertanyaan,
    Prodi,
)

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


def periode_out(p: PeriodeEdom) -> dict:
    return {
        "id": p.id,
        "semester": p.semester,
        "label": p.label,
        "tanggal_mulai": p.tanggal_mulai.isoformat(),
        "tanggal_selesai": p.tanggal_selesai.isoformat(),
        "is_active": p.is_active,
    }


def daftar_periode_data(db: Session) -> list[dict]:
    rows = db.scalars(
        select(PeriodeEdom).order_by(PeriodeEdom.is_active.desc(), PeriodeEdom.tanggal_mulai.desc())
    )
    return [periode_out(p) for p in rows]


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

    1. Skor Kompetensi (0-100) per kompetensi per responden: fmean(nilai 1..5) * 20
    2. rata-rata antar responden per kompetensi  -> input fuzzy kelompok
    3. inferensi Mamdani -> skor_fuzzy + klaster
    Setiap responden juga diinferensi sendiri untuk statistik distribusi klaster.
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
    eval_means = {eid: {k: fmean(v) * 20.0 for k, v in d.items()} for eid, d in per_eval.items()}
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


def semester_aktif(db: Session) -> str:
    aktif = db.scalar(select(PeriodeEdom.semester).where(PeriodeEdom.is_active.is_(True)))
    return aktif or get_settings().default_semester


def _prodi_bucket(kode: str, nama: str) -> dict:
    return {"kode": kode, "nama": nama, "total": 0, "sudah": 0, "belum": 0}


def _kumpulkan_progres_mahasiswa(
    db: Session, semester: str | None = None
) -> tuple[str, dict[str, set[int]], dict[str, set[int]], list]:
    """Kumpulkan penugasan per kelas, evaluasi per NIM, dan daftar Mahasiswa-Kelas-Prodi."""
    target_semester = semester or semester_aktif(db)

    penugasan_per_kelas: dict[str, set[int]] = {}
    all_pids: list[int] = []
    for pid, kode_kelas in db.execute(
        select(Penugasan.id, Penugasan.kelas).where(Penugasan.semester == target_semester)
    ):
        penugasan_per_kelas.setdefault(kode_kelas, set()).add(pid)
        all_pids.append(pid)

    eval_per_nim: dict[str, set[int]] = {}
    if all_pids:
        for nim, pid in db.execute(
            select(Evaluasi.nim, Evaluasi.penugasan_id).where(Evaluasi.penugasan_id.in_(all_pids))
        ):
            eval_per_nim.setdefault(nim, set()).add(pid)

    mhs_rows = db.execute(
        select(
            Mahasiswa.nim,
            Mahasiswa.nama,
            Kelas.kode,
            Kelas.semester_ke,
            Prodi.kode,
            Prodi.nama,
            Prodi.jenjang,
        )
        .join(Kelas, Kelas.id == Mahasiswa.kelas_id)
        .join(Prodi, Prodi.id == Kelas.prodi_id)
        .order_by(Prodi.id, Kelas.kode, Mahasiswa.nim)
    ).all()

    return target_semester, penugasan_per_kelas, eval_per_nim, mhs_rows


def _status_progres_riwayat(terisi: int, total_penugasan: int) -> tuple[str, str]:
    if total_penugasan > 0 and terisi >= total_penugasan:
        return "Lengkap", f"Lengkap ({terisi}/{total_penugasan})"
    if terisi > 0:
        return "Sebagian", f"Sebagian ({terisi}/{total_penugasan})"
    return "Belum", f"Belum (0/{total_penugasan})"


def ringkasan_dashboard_admin(db: Session, semester: str | None = None) -> dict:
    """Hitung KPI dashboard admin, rincian per Prodi, dan daftar mahasiswa belum tuntas."""
    target_semester, penugasan_per_kelas, eval_per_nim, mhs_rows = _kumpulkan_progres_mahasiswa(db, semester)

    prodi_rows = list(db.scalars(select(Prodi).order_by(Prodi.id)))
    per_prodi: dict[str, dict] = {p.kode: _prodi_bucket(p.kode, p.nama) for p in prodi_rows}

    sudah_tuntas = 0
    belum_tuntas = 0
    mahasiswa_belum: list[dict] = []

    for nim, nama, kelas_kode, _semester_ke, prodi_kode, prodi_nama, _jenjang in mhs_rows:
        kelas_pids = penugasan_per_kelas.get(kelas_kode, set())
        total_penugasan = len(kelas_pids)
        terisi = len(eval_per_nim.get(nim, set()) & kelas_pids) if total_penugasan else 0
        # Kelas tanpa penugasan belum bisa dianggap tuntas agar hitungan tuntas tidak menggelembung.
        tuntas = total_penugasan > 0 and terisi == total_penugasan

        bucket = per_prodi.setdefault(prodi_kode, _prodi_bucket(prodi_kode, prodi_nama))
        bucket["total"] += 1
        if tuntas:
            sudah_tuntas += 1
            bucket["sudah"] += 1
        else:
            belum_tuntas += 1
            bucket["belum"] += 1
            if total_penugasan == 0:
                status = "Belum Ada Penugasan (0/0)"
            else:
                _, status = _status_progres_riwayat(terisi, total_penugasan)
            mahasiswa_belum.append(
                {
                    "nim": nim,
                    "nama": nama,
                    "prodi_kode": prodi_kode,
                    "prodi_nama": prodi_nama,
                    "kelas": kelas_kode,
                    "terisi": terisi,
                    "total_penugasan": total_penugasan,
                    "status": status,
                }
            )

    return {
        "semester": target_semester,
        "akses_terbuka": akses_terbuka(db),
        "total_mahasiswa": len(mhs_rows),
        "sudah_tuntas": sudah_tuntas,
        "belum_tuntas": belum_tuntas,
        "per_prodi": list(per_prodi.values()),
        "mahasiswa_belum_tuntas": mahasiswa_belum,
    }


def riwayat_edom_admin(
    db: Session,
    semester: str | None = None,
    prodi: str | None = None,
    kelas: str | None = None,
    q: str | None = None,
) -> dict:
    """Daftar progres pengisian EDOM seluruh mahasiswa untuk satu semester."""
    target_semester, penugasan_per_kelas, eval_per_nim, mhs_rows = _kumpulkan_progres_mahasiswa(db, semester)

    prodi_filter = prodi.strip().upper() if prodi and prodi.strip() else None
    kelas_filter = kelas.strip().upper() if kelas and kelas.strip() else None
    keyword = q.strip().lower() if q and q.strip() else None

    mahasiswa: list[dict] = []
    for nim, nama, kelas_kode, semester_ke, prodi_kode, prodi_nama, prodi_jenjang in mhs_rows:
        if prodi_filter and prodi_kode.upper() != prodi_filter:
            continue
        if kelas_filter and kelas_kode.upper() != kelas_filter:
            continue
        if keyword and keyword not in nim.lower() and keyword not in nama.lower():
            continue

        kelas_pids = penugasan_per_kelas.get(kelas_kode, set())
        total_penugasan = len(kelas_pids)
        terisi = len(eval_per_nim.get(nim, set()) & kelas_pids) if total_penugasan else 0
        status_kategori, status_label = _status_progres_riwayat(terisi, total_penugasan)
        mahasiswa.append(
            {
                "nim": nim,
                "nama": nama,
                "prodi_kode": prodi_kode,
                "prodi_nama": prodi_nama,
                "prodi_jenjang": prodi_jenjang,
                "kelas": kelas_kode,
                "semester_ke": semester_ke,
                "terisi": terisi,
                "total_penugasan": total_penugasan,
                "status_kategori": status_kategori,
                "status": status_label,
            }
        )

    return {
        "semester": target_semester,
        "mahasiswa": mahasiswa,
    }
