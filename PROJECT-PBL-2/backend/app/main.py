from contextlib import asynccontextmanager

from fastapi import FastAPI
from sqlalchemy import text

from .database import SessionLocal, engine
from .models import Base
from .routers import admin, auth, fuzzy, hasil, public
from .seed import seed_all


def _migrate_jawaban_scale() -> None:
    """Migrasi tabel jawaban SQLite dari skala 1-3 ke 1-5 (1->1, 2->3, 3->5)."""
    if engine.dialect.name != "sqlite":
        return
    with engine.begin() as conn:
        ddl = conn.execute(
            text("SELECT sql FROM sqlite_master WHERE type='table' AND name='jawaban'")
        ).scalar()
        if not ddl or "BETWEEN 1 AND 3" not in ddl.upper():
            return
        conn.execute(text("PRAGMA foreign_keys=OFF"))
        conn.execute(
            text(
                """
                CREATE TABLE jawaban_new (
                    id INTEGER NOT NULL PRIMARY KEY,
                    evaluasi_id INTEGER NOT NULL,
                    pertanyaan_id INTEGER NOT NULL,
                    nilai INTEGER NOT NULL,
                    CONSTRAINT ck_jawaban_nilai CHECK (nilai BETWEEN 1 AND 5),
                    UNIQUE (evaluasi_id, pertanyaan_id),
                    FOREIGN KEY(evaluasi_id) REFERENCES evaluasi (id),
                    FOREIGN KEY(pertanyaan_id) REFERENCES pertanyaan (id)
                )
                """
            )
        )
        conn.execute(
            text(
                """
                INSERT INTO jawaban_new (id, evaluasi_id, pertanyaan_id, nilai)
                SELECT id, evaluasi_id, pertanyaan_id,
                    CASE nilai WHEN 1 THEN 1 WHEN 2 THEN 3 WHEN 3 THEN 5 ELSE nilai END
                FROM jawaban
                """
            )
        )
        conn.execute(text("DROP TABLE jawaban"))
        conn.execute(text("ALTER TABLE jawaban_new RENAME TO jawaban"))
        conn.execute(text("CREATE INDEX IF NOT EXISTS ix_jawaban_evaluasi_id ON jawaban (evaluasi_id)"))
        conn.execute(text("CREATE INDEX IF NOT EXISTS ix_jawaban_pertanyaan_id ON jawaban (pertanyaan_id)"))
        conn.execute(text("PRAGMA foreign_keys=ON"))


@asynccontextmanager
async def lifespan(_: FastAPI):
    Base.metadata.create_all(engine)
    _migrate_jawaban_scale()
    with SessionLocal() as db:
        seed_all(db)
    yield


app = FastAPI(
    title="EDOM Fuzzy Mamdani API",
    version="1.0.0",
    description="Backend EDOM: pengelolaan pertanyaan per semester, pengisian evaluasi, "
    "dan klasifikasi kinerja dosen (Kurang/Cukup/Baik) dengan fuzzy Mamdani.",
    lifespan=lifespan,
)
app.include_router(public.router)
app.include_router(auth.router)
app.include_router(hasil.router)
app.include_router(fuzzy.router)
app.include_router(admin.router)


@app.get("/health", tags=["system"])
def health():
    return {"status": "ok"}
