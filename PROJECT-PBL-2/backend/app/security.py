import secrets

from fastapi import Header, HTTPException

from .config import get_settings


def require_admin(x_api_key: str | None = Header(default=None)) -> None:
    expected = get_settings().admin_api_key.encode()
    given = (x_api_key or "").encode()
    if not secrets.compare_digest(given, expected):
        raise HTTPException(status_code=401, detail="API key admin tidak valid (header X-API-Key)")
