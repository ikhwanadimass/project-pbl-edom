from contextlib import asynccontextmanager

from fastapi import FastAPI

from .database import SessionLocal, engine
from .models import Base
from .routers import admin, auth, fuzzy, hasil, public
from .seed import seed_all


@asynccontextmanager
async def lifespan(_: FastAPI):
    Base.metadata.create_all(engine)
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
