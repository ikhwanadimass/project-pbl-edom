import secrets
from datetime import datetime, timedelta, timezone
from typing import Any

import bcrypt
from fastapi import Header, HTTPException, status
from jose import jwt
from jose.exceptions import JWTError

from .config import get_settings


def hash_password(password: str) -> str:
    return bcrypt.hashpw(password.encode("utf-8"), bcrypt.gensalt()).decode("utf-8")


def verify_password(plain_password: str, hashed_password: str) -> bool:
    return bcrypt.checkpw(plain_password.encode("utf-8"), hashed_password.encode("utf-8"))


def create_access_token(data: dict[str, Any], expires_delta: timedelta | None = None) -> str:
    settings = get_settings()
    to_encode = data.copy()
    expire = datetime.now(timezone.utc) + (expires_delta or timedelta(minutes=settings.access_token_expire_minutes))
    to_encode.update({"exp": expire})
    return jwt.encode(to_encode, settings.secret_key, algorithm=settings.algorithm)


def require_admin(x_api_key: str | None = Header(default=None)) -> None:
    expected = get_settings().admin_api_key.encode()
    given = (x_api_key or "").encode()
    if not secrets.compare_digest(given, expected):
        raise HTTPException(status_code=401, detail="API key admin tidak valid (header X-API-Key)")


def get_current_user(authorization: str | None = Header(default=None)) -> dict[str, str]:
    if not authorization or not authorization.lower().startswith("bearer "):
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Token autentikasi tidak ditemukan",
            headers={"WWW-Authenticate": "Bearer"},
        )
    token = authorization.split(None, 1)[1].strip()
    settings = get_settings()
    try:
        payload = jwt.decode(token, settings.secret_key, algorithms=[settings.algorithm])
        subject = payload.get("sub")
        role = payload.get("role")
        if not subject or not role:
            raise JWTError("Token tidak lengkap")
        return {"username": str(subject), "role": str(role)}
    except JWTError:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Token tidak valid atau sudah kedaluwarsa",
            headers={"WWW-Authenticate": "Bearer"},
        )


def require_roles(*roles: str):
    def dependency(authorization: str | None = Header(default=None)) -> dict[str, str]:
        user = get_current_user(authorization)
        if user["role"] not in roles:
            raise HTTPException(status_code=403, detail="Peran pengguna tidak memiliki akses")
        return user

    return dependency
