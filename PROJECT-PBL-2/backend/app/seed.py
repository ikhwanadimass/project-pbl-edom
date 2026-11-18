from sqlalchemy import func, inspect, select, text
from sqlalchemy.orm import Session

from .config import get_settings
from .models import Kompetensi, Kuesioner, Pengaturan, Pertanyaan, User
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


def seed_all(db: Session) -> None:
    if not db.scalar(select(func.count(Kompetensi.id))):
        for i, (kode, nama) in enumerate(KOMPETENSI_SEED, start=1):
            db.add(Kompetensi(kode=kode, nama=nama, urutan=i))
        db.commit()

    if db.get(Pengaturan, "kuisioner_open") is None:
        db.add(Pengaturan(key="kuisioner_open", value="true"))
        db.commit()

    if not db.scalar(select(func.count(Kuesioner.id))):
        sem = get_settings().default_semester
        k = Kuesioner(semester=sem, nama=f"EDOM {sem}", status="aktif")
        db.add(k)
        db.flush()
        komp = {c.kode: c.id for c in db.scalars(select(Kompetensi))}
        for kode, daftar in PERTANYAAN_DEFAULT.items():
            for urutan, teks in enumerate(daftar, start=1):
                db.add(Pertanyaan(kuesioner_id=k.id, kompetensi_id=komp[kode], urutan=urutan, teks=teks))
        db.commit()

    if not db.scalar(select(func.count(User.id))):
        # Sinkronkan akun lama db_pbl/users ke app_users tanpa mengubah tabel legacy.
        if inspect(db.bind).has_table("users"):
            legacy = db.execute(text("SELECT nim, password FROM users")).all()
            for row in legacy:
                username = str(row.nim)
                role = "admin" if username.lower() == "admin" else (
                    "dosen" if inspect(db.bind).has_table("penugasan") and db.execute(
                        text("SELECT 1 FROM penugasan WHERE id_dosen = :nim"),
                        {"nim": username},
                    ).first() else "mahasiswa"
                )
                db.add(User(
                    username=username,
                    hashed_password=hash_password(str(row.password)),
                    role=role,
                    nim_nip=username,
                ))
        else:
            db.add(User(username="admin", hashed_password=hash_password("password123"), role="admin", nim_nip="ADMIN01"))
            db.add(User(username="dosen1", hashed_password=hash_password("password123"), role="dosen", nim_nip="19800101"))
            db.add(User(username="mhs1", hashed_password=hash_password("password123"), role="mahasiswa", nim_nip="2023001"))
        db.commit()
        db.commit()
