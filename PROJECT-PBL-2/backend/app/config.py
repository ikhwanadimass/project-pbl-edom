import os
from functools import lru_cache


class Settings:
    def __init__(self) -> None:
        # SQLite untuk development. Untuk SQL Server / MySQL (lihat .env.example):
        # mssql+pyodbc://@HOST\SQLEXPRESS/db_pbl?driver=ODBC+Driver+17+for+SQL+Server&trusted_connection=yes
        # mysql+pymysql://root:@localhost:3306/db_pbl
        self.database_url = os.getenv("DATABASE_URL", "sqlite:///./edom.db")
        # Kunci sederhana untuk endpoint admin (header X-API-Key). WAJIB diganti di produksi.
        self.admin_api_key = os.getenv("ADMIN_API_KEY", "dev-admin-key")
        self.default_semester = os.getenv("DEFAULT_SEMESTER", "2026/2027-Ganjil")
        self.secret_key = os.getenv("SECRET_KEY", "super-secret-key-for-edom-jwt")
        self.algorithm = os.getenv("ALGORITHM", "HS256")
        self.access_token_expire_minutes = int(os.getenv("ACCESS_TOKEN_EXPIRE_MINUTES", "1440"))


@lru_cache
def get_settings() -> Settings:
    return Settings()
