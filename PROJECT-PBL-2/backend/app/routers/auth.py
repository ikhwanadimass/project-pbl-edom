import secrets

from fastapi import APIRouter, Depends, HTTPException, status
from sqlalchemy import inspect, select, text
from sqlalchemy.orm import Session

from ..database import get_db
from ..models import User
from ..schemas import LoginIn, LoginOut
from ..security import create_access_token, verify_password

router = APIRouter(prefix="/auth", tags=["auth"])


@router.post("/login", response_model=LoginOut)
def login(payload: LoginIn, db: Session = Depends(get_db)):
    user = db.scalar(select(User).where(User.username == payload.username))
    if user:
        valid = verify_password(payload.password, user.hashed_password)
        role = user.role
        nim_nip = user.nim_nip
    else:
        valid = False
        role = ""
        nim_nip = payload.username
        # Kompatibilitas: database lama db_pbl memiliki tabel users (nim/password).
        bind = db.get_bind()
        if inspect(bind).has_table("users"):
            row = db.execute(
                text("SELECT nim, password FROM users WHERE nim = :username"),
                {"username": payload.username},
            ).first()
            if row:
                valid = secrets.compare_digest(str(row.password), payload.password)
                nim_nip = str(row.nim)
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
    
    access_token = create_access_token(data={"sub": payload.username, "role": role})
    return LoginOut(access_token=access_token, token_type="bearer", role=role)
