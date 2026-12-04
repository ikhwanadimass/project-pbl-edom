from datetime import date

from sqlalchemy import func, inspect, select, text
from sqlalchemy.orm import Session

from .config import get_settings
from .models import (
    Dosen,
    Kelas,
    Kompetensi,
    Kuesioner,
    Mahasiswa,
    MataKuliah,
    Pengaturan,
    Penugasan,
    PeriodeEdom,
    Pertanyaan,
    Prodi,
    User,
)
from .security import hash_password

KOMPETENSI_SEED = [
    ("pedagogik", "Kompetensi Pedagogik"),
    ("profesional", "Kompetensi Profesional"),
    ("kepribadian", "Kompetensi Kepribadian"),
    ("sosial", "Kompetensi Sosial"),
]

# Kuesioner awal (27 butir) dari form EDOM. Admin bisa membuat versi baru tiap semester.
PERTANYAAN_DEFAULT: dict[str, list[str]] = {
    "pedagogik": [
        "Kesiapan memberikan kuliah dan/atau praktek/praktikum",
        "Keteraturan dan ketertiban penyelenggaraan perkuliahan",
        "Kemampuan menghidupkan suasana kelas",
        "Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas",
        "Pemanfaatan media dan teknologi pembelajaran",
        "Keanekaragaman cara pengukuran/penilaian hasil belajar",
        "Pemberian umpan balik terhadap tugas/penilaian",
        "Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah",
        "Kesesuaian nilai yang diberikan dengan hasil belajar",
    ],
    "profesional": [
        "Kemampuan menjelaskan pokok bahasan/topik secara tepat sesuai Garis-garis Besar Pengajaran (GBPP) dan Satuan Acara Pengajaran (SAP)",
        "Kemampuan memberi contoh relevan dari konsep yang diajarkan berdasarkan Program Studi",
        "Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan bidang/topik lain",
        "Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan konteks kehidupan",
        "Penguasaan akan isu-isu mutakhir dalam bidang yang diajarkan (kemutakhiran bahan/referensi kuliah)",
        "Penggunaan hasil-hasil penelitian untuk meningkatkan kualitas perkuliahan",
        "Pelibatan mahasiswa dalam penelitian/kajian dan atau pengembangan/rekayasa/desain yang dilakukan dosen",
        "Kemampuan menggunakan beragam teknologi komunikasi",
    ],
    "kepribadian": [
        "Kewibawaan sebagai pribadi dosen",
        "Kearifan dalam mengambil keputusan",
        "Menjadi contoh dalam bersikap dan berperilaku",
        "Satu kata dan tindakan",
        "Kemampuan mengendalikan diri dalam berbagai situasi dan kondisi",
        "Adil dalam memperlakukan mahasiswa",
    ],
    "sosial": [
        "Kemampuan menyampaikan pendapat",
        "Kemampuan menerima kritik, saran, dan pendapat dari mahasiswa",
        "Mengenal dengan baik mahasiswa yang mengikuti kuliahnya",
        "Toleransi terhadap keberagaman mahasiswa",
    ],
}

PRODI_SEED = [
    ("TI", "Teknik Informatika", "D3"),
    ("TMJ", "Teknik Multimedia dan Jaringan", "D4"),
    ("TMD", "Teknik Multimedia Digital", "D4"),
    ("RKS", "Rekayasa Keamanan Siber", "D4"),
]

KELAS_SEED = [
    ("TI-1A", "TI", 1),
    ("TI-2A", "TI", 2),
    ("TI-3A", "TI", 3),
    ("TI-3B", "TI", 3),
    ("TI-3C", "TI", 3),
    ("TI-4A", "TI", 4),
    ("TMJ-1A", "TMJ", 1),
    ("TMJ-2A", "TMJ", 2),
    ("TMJ-3A", "TMJ", 3),
    ("TMJ-3B", "TMJ", 3),
    ("TMD-1A", "TMD", 1),
    ("TMD-2A", "TMD", 2),
    ("TMD-3A", "TMD", 3),
    ("TMD-3B", "TMD", 3),
    ("RKS-1A", "RKS", 1),
    ("RKS-2A", "RKS", 2),
    ("RKS-3A", "RKS", 3),
    ("RKS-3B", "RKS", 3),
]

DOSEN_SEED = [
    ("19750101", "Dr. Budi Santoso, M.Kom.", "TI"),
    ("19800101", "Dr. Siti Aminah, M.T.", "TI"),
    ("19820315", "Andi Wijaya, S.Kom., M.Cs.", "TMJ"),
    ("19850720", "Rina Kusuma, S.T., M.Kom.", "TMD"),
    ("19881105", "Hendra Pratama, M.Kom.", "RKS"),
]

MATA_KULIAH_SEED = [
    ("IF301", "Kecerdasan Buatan", 3),
    ("IF302", "Basis Data", 3),
    ("IF303", "Pemrograman Visual", 3),
    ("IF304", "Sistem Operasi", 3),
    ("IF305", "Jaringan Komputer", 3),
    ("IF306", "Keamanan Siber", 3),
    ("IF307", "Desain Multimedia", 2),
    ("IF308", "Teknologi Web", 3),
]

PERIODE_SEED = [
    ("2025/2026-Genap", "2025/2026 Genap", date(2026, 6, 1), date(2026, 6, 30), False),
    ("2026/2027-Ganjil", "2026/2027 Ganjil", date(2026, 11, 1), date(2026, 12, 15), True),
]

_MAHASISWA_NAMED: dict[str, list[tuple[str, str]]] = {
    "TI-3A": [("2023001", "Bima Pratama"), ("2023002", "Citra Dewi")],
    "TI-3C": [("2507411056", "Danar Gading"), ("2507411057", "Aulia Rahman")],
}


def _build_mahasiswa_seed() -> list[tuple[str, str, str]]:
    """Bangun daftar (nim, nama, kode_kelas) agar tiap kelas memiliki minimal 2 mahasiswa."""
    rows: list[tuple[str, str, str]] = []
    for idx, (kode_kelas, _, _) in enumerate(KELAS_SEED, start=1):
        if kode_kelas in _MAHASISWA_NAMED:
            for nim, nama in _MAHASISWA_NAMED[kode_kelas]:
                rows.append((nim, nama, kode_kelas))
        else:
            prefix = f"2507{idx:02d}"
            rows.append((f"{prefix}01", f"Mahasiswa {kode_kelas} 1", kode_kelas))
            rows.append((f"{prefix}02", f"Mahasiswa {kode_kelas} 2", kode_kelas))
    return rows


def _seed_kompetensi(db: Session) -> None:
    existing = set(db.scalars(select(Kompetensi.kode)))
    for i, (kode, nama) in enumerate(KOMPETENSI_SEED, start=1):
        if kode not in existing:
            db.add(Kompetensi(kode=kode, nama=nama, urutan=i))
    db.commit()


def _seed_pengaturan(db: Session) -> None:
    if db.get(Pengaturan, "kuisioner_open") is None:
        db.add(Pengaturan(key="kuisioner_open", value="true"))
        db.commit()


def _seed_periode(db: Session) -> None:
    existing = set(db.scalars(select(PeriodeEdom.semester)))
    for semester, label, mulai, selesai, is_active in PERIODE_SEED:
        if semester not in existing:
            db.add(
                PeriodeEdom(
                    semester=semester,
                    label=label,
                    tanggal_mulai=mulai,
                    tanggal_selesai=selesai,
                    is_active=is_active,
                )
            )
    db.commit()


def _seed_kuesioner(db: Session) -> None:
    if db.scalar(select(func.count(Kuesioner.id))):
        return
    sem = get_settings().default_semester
    k = Kuesioner(semester=sem, nama=f"EDOM {sem}", status="aktif")
    db.add(k)
    db.flush()
    komp = {c.kode: c.id for c in db.scalars(select(Kompetensi))}
    for kode, daftar in PERTANYAAN_DEFAULT.items():
        for urutan, teks in enumerate(daftar, start=1):
            db.add(Pertanyaan(kuesioner_id=k.id, kompetensi_id=komp[kode], urutan=urutan, teks=teks))
    db.commit()


def _seed_akademik(db: Session) -> tuple[dict[str, Kelas], list[tuple[str, str, str]], list[tuple[str, str, str]]]:
    prodi_map = {p.kode: p for p in db.scalars(select(Prodi))}
    for kode, nama, jenjang in PRODI_SEED:
        if kode not in prodi_map:
            p = Prodi(kode=kode, nama=nama, jenjang=jenjang)
            db.add(p)
            prodi_map[kode] = p
    db.flush()

    kelas_map = {k.kode: k for k in db.scalars(select(Kelas))}
    for kode_kelas, kode_prodi, sem_ke in KELAS_SEED:
        if kode_kelas not in kelas_map:
            k = Kelas(kode=kode_kelas, prodi_id=prodi_map[kode_prodi].id, semester_ke=sem_ke)
            db.add(k)
            kelas_map[kode_kelas] = k
    db.flush()

    existing_nip = set(db.scalars(select(Dosen.nip)))
    for nip, nama, kode_prodi in DOSEN_SEED:
        if nip not in existing_nip:
            db.add(Dosen(nip=nip, nama=nama, prodi_id=prodi_map[kode_prodi].id))

    existing_mata_kuliah = set(db.scalars(select(MataKuliah.kode)))
    for kode_mata_kuliah, nama_mata_kuliah, sks in MATA_KULIAH_SEED:
        if kode_mata_kuliah not in existing_mata_kuliah:
            db.add(MataKuliah(kode=kode_mata_kuliah, nama=nama_mata_kuliah, sks=sks))

    mhs_rows = _build_mahasiswa_seed()
    existing_nim = set(db.scalars(select(Mahasiswa.nim)))
    for nim, nama, kode_kelas in mhs_rows:
        if nim not in existing_nim:
            db.add(Mahasiswa(nim=nim, nama=nama, kelas_id=kelas_map[kode_kelas].id))
            existing_nim.add(nim)

    db.commit()
    return kelas_map, DOSEN_SEED, mhs_rows


def _seed_penugasan_contoh(db: Session) -> None:
    sem = get_settings().default_semester
    dosen_nama = {nip: nama for nip, nama, _ in DOSEN_SEED}
    kelas_counts = {
        kode: count
        for kode, count in db.execute(
            select(Kelas.kode, func.count(Mahasiswa.id))
            .join(Mahasiswa, Mahasiswa.kelas_id == Kelas.id)
            .group_by(Kelas.kode)
        )
    }

    samples = [
        ("TI-3C", "19750101", "Pemrograman Visual", sem),
        ("TI-3A", "19800101", "Sistem Operasi", sem),
        ("TI-3A", "19800101", "Jaringan Komputer", sem),
        ("TMJ-3A", "19820315", "Teknologi Web", sem),
    ]
    existing = {
        (p.kelas, p.id_dosen, p.matkul, p.semester)
        for p in db.scalars(select(Penugasan))
    }
    for kode_kelas, nip, matkul, semester in samples:
        key = (kode_kelas, nip, matkul, semester)
        if key not in existing:
            db.add(
                Penugasan(
                    kelas=kode_kelas,
                    id_dosen=nip,
                    nama_dosen=dosen_nama[nip],
                    matkul=matkul,
                    semester=semester,
                    total_mhs=max(kelas_counts.get(kode_kelas, 2), 1),
                )
            )
    db.commit()


def _seed_users(
    db: Session,
    dosen_rows: list[tuple[str, str, str]],
    mhs_rows: list[tuple[str, str, str]],
) -> None:
    existing_map = {u.username: u for u in db.scalars(select(User))}
    # Hitung hash default sekali agar seeding puluhan akun tetap cepat di test maupun startup.
    default_pw_hash = hash_password("password123")
    has_legacy_users = inspect(db.bind).has_table("users")

    if has_legacy_users:
        legacy = db.execute(text("SELECT nim, nama, password FROM users")).all()
        for row in legacy:
            username = str(row.nim)
            legacy_nama = str(row.nama) if getattr(row, "nama", None) else None
            if username in existing_map:
                if existing_map[username].nama is None and legacy_nama:
                    existing_map[username].nama = legacy_nama
                continue
            role = (
                "admin"
                if username.lower() == "admin"
                else (
                    "dosen"
                    if inspect(db.bind).has_table("penugasan")
                    and db.execute(
                        text("SELECT 1 FROM penugasan WHERE id_dosen = :nim"),
                        {"nim": username},
                    ).first()
                    else "mahasiswa"
                )
            )
            user = User(
                username=username,
                hashed_password=hash_password(str(row.password)),
                role=role,
                nim_nip=username,
                nama=legacy_nama,
            )
            db.add(user)
            existing_map[username] = user

    accounts: list[tuple[str, str, str, str]] = [
        ("admin", "Administrator EDOM", "admin", "ADMIN01"),
        ("dosen1", "Dr. Siti Aminah, M.T.", "dosen", "19800101"),
        ("mhs1", "Bima Pratama", "mahasiswa", "2023001"),
        *((nip, nama, "dosen", nip) for nip, nama, _ in dosen_rows),
        *((nim, nama, "mahasiswa", nim) for nim, nama, _ in mhs_rows),
    ]
    for username, nama, role, nim_nip in accounts:
        if username in existing_map:
            if existing_map[username].nama is None:
                existing_map[username].nama = nama
            continue
        user = User(
            username=username,
            hashed_password=default_pw_hash,
            role=role,
            nim_nip=nim_nip,
            nama=nama,
        )
        db.add(user)
        existing_map[username] = user

    if has_legacy_users:
        legacy_nims = {str(r.nim) for r in db.execute(text("SELECT nim FROM users")).all()}
        for nip, nama, _ in dosen_rows:
            if nip not in legacy_nims:
                db.execute(
                    text("INSERT INTO users (nim, nama, password) VALUES (:nim, :nama, :pw)"),
                    {"nim": nip, "nama": nama, "pw": "password123"},
                )
                legacy_nims.add(nip)
        for nim, nama, _ in mhs_rows:
            if nim not in legacy_nims:
                db.execute(
                    text("INSERT INTO users (nim, nama, password) VALUES (:nim, :nama, :pw)"),
                    {"nim": nim, "nama": nama, "pw": "password123"},
                )
                legacy_nims.add(nim)

    db.commit()


def seed_all(db: Session) -> None:
    _seed_kompetensi(db)
    _seed_pengaturan(db)
    _seed_periode(db)
    _seed_kuesioner(db)
    _, dosen_rows, mhs_rows = _seed_akademik(db)
    _seed_penugasan_contoh(db)
    _seed_users(db, dosen_rows, mhs_rows)
