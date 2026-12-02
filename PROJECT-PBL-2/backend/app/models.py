from datetime import date, datetime, timezone

from sqlalchemy import Boolean, CheckConstraint, Date, DateTime, ForeignKey, String, Unicode, UniqueConstraint
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, relationship


def _now() -> datetime:
    return datetime.now(timezone.utc).replace(tzinfo=None)  # UTC polos; cocok untuk DATETIME SQL Server


class Base(DeclarativeBase):
    pass


class Kompetensi(Base):
    """4 kompetensi tetap (jumlah input fuzzy). Isi pertanyaannya yang dinamis."""

    __tablename__ = "kompetensi"
    id: Mapped[int] = mapped_column(primary_key=True)
    kode: Mapped[str] = mapped_column(String(30), unique=True)
    nama: Mapped[str] = mapped_column(Unicode(60))
    urutan: Mapped[int]


class Kuesioner(Base):
    """Satu set pertanyaan EDOM untuk satu semester. status: draft | aktif | arsip."""

    __tablename__ = "kuesioner"
    id: Mapped[int] = mapped_column(primary_key=True)
    semester: Mapped[str] = mapped_column(String(30), index=True)
    nama: Mapped[str] = mapped_column(Unicode(120))
    status: Mapped[str] = mapped_column(String(10), default="draft")
    created_at: Mapped[datetime] = mapped_column(DateTime, default=_now)
    pertanyaan: Mapped[list["Pertanyaan"]] = relationship(
        back_populates="kuesioner", cascade="all, delete-orphan"
    )


class Pertanyaan(Base):
    __tablename__ = "pertanyaan"
    id: Mapped[int] = mapped_column(primary_key=True)
    kuesioner_id: Mapped[int] = mapped_column(ForeignKey("kuesioner.id"), index=True)
    kompetensi_id: Mapped[int] = mapped_column(ForeignKey("kompetensi.id"))
    urutan: Mapped[int]  # urutan di dalam kompetensinya
    teks: Mapped[str] = mapped_column(Unicode(1000))
    kuesioner: Mapped[Kuesioner] = relationship(back_populates="pertanyaan")
    kompetensi: Mapped[Kompetensi] = relationship(lazy="joined")


class Penugasan(Base):
    """Paket EDOM: kelas + dosen + mata kuliah + semester (FormAdminKelolaEdom)."""

    __tablename__ = "penugasan"
    __table_args__ = (UniqueConstraint("kelas", "id_dosen", "matkul", "semester"),)
    id: Mapped[int] = mapped_column(primary_key=True)
    kelas: Mapped[str] = mapped_column(String(30), index=True)
    id_dosen: Mapped[str] = mapped_column(String(30), index=True)
    nama_dosen: Mapped[str] = mapped_column(Unicode(120))
    matkul: Mapped[str] = mapped_column(Unicode(120))
    semester: Mapped[str] = mapped_column(String(30), index=True)
    total_mhs: Mapped[int]


class Evaluasi(Base):
    """Satu mahasiswa mengisi satu penugasan (maksimal sekali)."""

    __tablename__ = "evaluasi"
    __table_args__ = (UniqueConstraint("penugasan_id", "nim"),)
    id: Mapped[int] = mapped_column(primary_key=True)
    penugasan_id: Mapped[int] = mapped_column(ForeignKey("penugasan.id"), index=True)
    kuesioner_id: Mapped[int] = mapped_column(ForeignKey("kuesioner.id"), index=True)
    nim: Mapped[str] = mapped_column(String(30), index=True)
    saran: Mapped[str | None] = mapped_column(Unicode(2000), nullable=True)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=_now)
    jawaban: Mapped[list["Jawaban"]] = relationship(cascade="all, delete-orphan")


class Jawaban(Base):
    __tablename__ = "jawaban"
    __table_args__ = (
        UniqueConstraint("evaluasi_id", "pertanyaan_id"),
        CheckConstraint("nilai BETWEEN 1 AND 5", name="ck_jawaban_nilai"),
    )
    id: Mapped[int] = mapped_column(primary_key=True)
    evaluasi_id: Mapped[int] = mapped_column(ForeignKey("evaluasi.id"), index=True)
    pertanyaan_id: Mapped[int] = mapped_column(ForeignKey("pertanyaan.id"), index=True)
    nilai: Mapped[int]


class Pengaturan(Base):
    __tablename__ = "pengaturan"
    key: Mapped[str] = mapped_column(String(50), primary_key=True)
    value: Mapped[str] = mapped_column(String(200))


class User(Base):
    __tablename__ = "app_users"
    id: Mapped[int] = mapped_column(primary_key=True)
    username: Mapped[str] = mapped_column(String(50), unique=True, index=True)
    hashed_password: Mapped[str] = mapped_column(String(255))
    role: Mapped[str] = mapped_column(String(20))  # admin, dosen, mahasiswa
    nim_nip: Mapped[str | None] = mapped_column(String(30), nullable=True)
    nama: Mapped[str | None] = mapped_column(Unicode(120), nullable=True)


class Prodi(Base):
    """Program studi (TI, TMJ, TMD, RKS)."""

    __tablename__ = "prodi"
    id: Mapped[int] = mapped_column(primary_key=True)
    kode: Mapped[str] = mapped_column(String(20), unique=True, index=True)
    nama: Mapped[str] = mapped_column(Unicode(120))
    jenjang: Mapped[str] = mapped_column(String(10), default="D4")
    kelas: Mapped[list["Kelas"]] = relationship(back_populates="prodi")


class Kelas(Base):
    """Rombongan belajar dalam satu Prodi dan tingkat semester."""

    __tablename__ = "kelas"
    id: Mapped[int] = mapped_column(primary_key=True)
    kode: Mapped[str] = mapped_column(String(30), unique=True, index=True)
    prodi_id: Mapped[int] = mapped_column(ForeignKey("prodi.id"), index=True)
    semester_ke: Mapped[int]
    prodi: Mapped[Prodi] = relationship(back_populates="kelas")
    mahasiswa: Mapped[list["Mahasiswa"]] = relationship(back_populates="kelas")


class Dosen(Base):
    """Dosen yang diidentifikasi dengan NIP."""

    __tablename__ = "dosen"
    id: Mapped[int] = mapped_column(primary_key=True)
    nip: Mapped[str] = mapped_column(String(30), unique=True, index=True)
    nama: Mapped[str] = mapped_column(Unicode(120))
    prodi_id: Mapped[int | None] = mapped_column(ForeignKey("prodi.id"), nullable=True)


class Mahasiswa(Base):
    """Peserta didik diidentifikasi dengan NIM dan terdaftar pada tepat satu Kelas."""

    __tablename__ = "mahasiswa"
    id: Mapped[int] = mapped_column(primary_key=True)
    nim: Mapped[str] = mapped_column(String(30), unique=True, index=True)
    nama: Mapped[str] = mapped_column(Unicode(120))
    kelas_id: Mapped[int] = mapped_column(ForeignKey("kelas.id"), index=True)
    kelas: Mapped[Kelas] = relationship(back_populates="mahasiswa")


class MataKuliah(Base):
    """Satuan pembelajaran yang diajarkan oleh Dosen."""

    __tablename__ = "mata_kuliah"
    id: Mapped[int] = mapped_column(primary_key=True)
    kode: Mapped[str] = mapped_column(String(30), unique=True, index=True)
    nama: Mapped[str] = mapped_column(Unicode(120))
    sks: Mapped[int] = mapped_column(default=2)


class PeriodeEdom(Base):
    """Rentang waktu resmi pengisian Evaluasi pada satu semester akademik."""

    __tablename__ = "periode_edom"
    id: Mapped[int] = mapped_column(primary_key=True)
    semester: Mapped[str] = mapped_column(String(30), unique=True, index=True)
    label: Mapped[str] = mapped_column(Unicode(100))
    tanggal_mulai: Mapped[date] = mapped_column(Date)
    tanggal_selesai: Mapped[date] = mapped_column(Date)
    is_active: Mapped[bool] = mapped_column(Boolean, default=False)
