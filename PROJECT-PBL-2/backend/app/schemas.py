import re
from typing import Annotated

from pydantic import AfterValidator, BaseModel, Field, field_validator

from .fuzzy.edom_config import KOMPETENSI

_SEM_RE = re.compile(r"^\s*(\d{4})\s*/\s*(\d{4})\s*-\s*(ganjil|genap)\s*$", re.I)


def normalize_semester(v: str) -> str:
    """'2026/2027 - ganjil' dan '2026/2027-Ganjil' (dua format yang beredar di
    dokumentasi project) disatukan menjadi '2026/2027-Ganjil'."""
    m = _SEM_RE.match(v)
    if not m:
        raise ValueError("Format semester harus 'YYYY/YYYY-Ganjil' atau 'YYYY/YYYY-Genap'")
    y1, y2 = int(m[1]), int(m[2])
    if y2 != y1 + 1:
        raise ValueError("Tahun akademik harus berurutan, contoh 2026/2027")
    return f"{y1}/{y2}-{m[3].capitalize()}"


Semester = Annotated[str, AfterValidator(normalize_semester)]
Kode = Annotated[str, Field(min_length=1, max_length=30)]
Nim = Annotated[str, Field(min_length=3, max_length=30, pattern=r"^\S+$")]


# ---------- Admin: kuesioner & pertanyaan ----------
class KuesionerCreate(BaseModel):
    semester: Semester
    nama: str | None = Field(default=None, max_length=120)
    salin_dari_id: int | None = Field(default=None, description="Salin semua pertanyaan dari kuesioner ini")


class PertanyaanIn(BaseModel):
    kompetensi_kode: str
    teks: str = Field(min_length=5, max_length=1000)
    urutan: int | None = Field(default=None, ge=1, description="Kosong = taruh paling akhir")

    @field_validator("kompetensi_kode")
    @classmethod
    def _kode(cls, v: str) -> str:
        if v not in KOMPETENSI:
            raise ValueError(f"kompetensi_kode harus salah satu dari: {', '.join(KOMPETENSI)}")
        return v


class PertanyaanUpdate(BaseModel):
    kompetensi_kode: str | None = None
    teks: str | None = Field(default=None, min_length=5, max_length=1000)
    urutan: int | None = Field(default=None, ge=1)

    @field_validator("kompetensi_kode")
    @classmethod
    def _kode(cls, v: str | None) -> str | None:
        if v is not None and v not in KOMPETENSI:
            raise ValueError(f"kompetensi_kode harus salah satu dari: {', '.join(KOMPETENSI)}")
        return v


# ---------- Admin: penugasan & akses ----------
class PenugasanIn(BaseModel):
    kelas: Kode
    id_dosen: Kode
    nama_dosen: str | None = Field(default=None, min_length=1, max_length=120)
    matkul: str = Field(min_length=1, max_length=120)
    semester: Semester
    total_mhs: int | None = Field(default=None, ge=1, le=1000)


class AksesIn(BaseModel):
    terbuka: bool


# ---------- Mahasiswa: pengisian ----------
class JawabanIn(BaseModel):
    pertanyaan_id: int
    nilai: int = Field(ge=1, le=5)


class EvaluasiIn(BaseModel):
    nim: Nim
    jawaban: list[JawabanIn] = Field(min_length=1)
    saran: str | None = Field(default=None, max_length=2000)


# ---------- Auth ----------
class LoginIn(BaseModel):
    username: str = Field(min_length=1, max_length=50)
    password: str = Field(min_length=1, max_length=100)


class LoginOut(BaseModel):
    access_token: str
    token_type: str = "bearer"
    role: str
    nim_nip: str | None = None
    nama: str
    kelas: str | None = None


# ---------- Fuzzy ----------
class HitungIn(BaseModel):
    skor: dict[str, float] = Field(
        examples=[{"pedagogik": 85.0, "profesional": 78.0, "kepribadian": 90.0, "sosial": 82.0}]
    )
    detail: bool = False

    @field_validator("skor")
    @classmethod
    def _cek(cls, v: dict[str, float]) -> dict[str, float]:
        if set(v) != set(KOMPETENSI):
            raise ValueError(f"skor harus berisi tepat kunci: {', '.join(KOMPETENSI)}")
        for k, x in v.items():
            if not 0 <= x <= 100:
                raise ValueError(f"skor '{k}' harus di antara 0 dan 100")
        return v
