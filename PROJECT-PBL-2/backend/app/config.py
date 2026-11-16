import os
from functools import lru_cache


class Settings:
    def __init__(self) -> None:
        # SQLite untuk development. Untuk SQL Server (db_pbl yang dipakai app VB.NET):
        # mssql+pyodbc://@HOST\SQLEXPRESS/db_pbl?driver=ODBC+Driver+17+for+SQL+Server&trusted_connection=yes
        self.database_url = os.getenv("DATABASE_URL", "sqlite:///./edom.db")
        # Kunci sederhana untuk endpoint admin (header X-API-Key). WAJIB diganti di produksi.
        self.admin_api_key = os.getenv("ADMIN_API_KEY", "dev-admin-key")
        self.default_semester = os.getenv("DEFAULT_SEMESTER", "2026/2027-Ganjil")


@lru_cache
def get_settings() -> Settings:
    return Settings()
