import secrets

from fastapi import APIRouter, Depends, HTTPException, status
from sqlalchemy import inspect, select, text
from sqlalchemy.orm import Session

from ..database import get_db
from ..models import Dosen, Mahasiswa, User
from ..schemas import LoginIn, LoginOut
from ..security import create_access_token, verify_password

router = APIRouter(prefix="/auth", tags=["auth"])


def _resolve_identity(
    db: Session,
    role: str,
    nim_nip: str | None,
    fallback_nama: str | None,
    fallback_username: str,
) -> tuple[str, str | None]:
    """Ambil nama lengkap asli dan kelas (khusus mahasiswa) dari database."""
    identifier = nim_nip or fallback_username
    if role == "mahasiswa":
        mhs = db.scalar(select(Mahasiswa).where(Mahasiswa.nim == identifier))
        if mhs:
            kelas_kode = mhs.kelas.kode if mhs.kelas else None
            return mhs.nama, kelas_kode
    elif role == "dosen":
        dosen = db.scalar(select(Dosen).where(Dosen.nip == identifier))
        if dosen:
            return dosen.nama, None
    return fallback_nama or fallback_username, None


@router.post("/login", response_model=LoginOut)
def login(payload: LoginIn, db: Session = Depends(get_db)):
    user = db.scalar(select(User).where(User.username == payload.username))
    fallback_nama: str | None = None
    if user:
        valid = verify_password(payload.password, user.hashed_password)
        role = user.role
        nim_nip = user.nim_nip
        fallback_nama = user.nama
    else:
        valid = False
        role = ""
        nim_nip = payload.username
        # Kompatibilitas: database lama db_pbl memiliki tabel users (nim/password).
        bind = db.get_bind()
        if inspect(bind).has_table("users"):
            row = db.execute(
                text("SELECT nim, nama, password FROM users WHERE nim = :username"),
                {"username": payload.username},
            ).first()
            if row:
                valid = secrets.compare_digest(str(row.password), payload.password)
                nim_nip = str(row.nim)
                fallback_nama = str(row.nama) if getattr(row, "nama", None) else None
                if payload.username.lower() == "admin":
                    role = "admin"
                elif inspect(bind).has_table("penugasan") and db.execute(
                    text("SELECT 1 FROM penugasan WHERE id_dosen = :nim"),
                    {"nim": payload.username},
                ).first():
                    role = "dosen"
                else:
                    role = "mahasiswa"

    if not valid:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Username atau password salah",
            headers={"WWW-Authenticate": "Bearer"},
        )

    nama, kelas = _resolve_identity(db, role, nim_nip, fallback_nama, payload.username)
    access_token = create_access_token(data={"sub": nim_nip or payload.username, "role": role})
    return LoginOut(
        access_token=access_token,
        token_type="bearer",
        role=role,
        nim_nip=nim_nip,
        nama=nama,
        kelas=kelas,
    )
