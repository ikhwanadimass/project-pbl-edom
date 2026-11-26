import pytest
from fastapi.testclient import TestClient
from sqlalchemy import func, select
from sqlalchemy.orm import sessionmaker

from app.database import get_db, make_engine
from app.main import app
from app.models import (
    Base,
    Dosen,
    Kelas,
    Kompetensi,
    Kuesioner,
    Mahasiswa,
    MataKuliah,
    Penugasan,
    PeriodeEdom,
    Prodi,
    User,
)
from app.seed import seed_all


@pytest.fixture()
def seeded_env():
    engine = make_engine("sqlite://")
    Base.metadata.create_all(engine)
    Session = sessionmaker(bind=engine, autoflush=False, expire_on_commit=False)
    with Session() as s:
        seed_all(s)

    def override():
        db = Session()
        try:
            yield db
        finally:
            db.close()

    app.dependency_overrides[get_db] = override
    yield TestClient(app), Session
    app.dependency_overrides.clear()
    engine.dispose()


def test_periode_endpoint_returns_seeded_periods(seeded_env):
    client, _ = seeded_env
    res = client.get("/periode")
    assert res.status_code == 200
    data = res.json()
    assert isinstance(data, list)
    assert len(data) >= 2

    first = data[0]
    assert set(["id", "semester", "label", "tanggal_mulai", "tanggal_selesai", "is_active"]).issubset(first.keys())
    active = [p for p in data if p["is_active"] is True]
    assert len(active) == 1
    assert active[0]["semester"] == "2026/2027-Ganjil"
    assert active[0]["tanggal_mulai"] < active[0]["tanggal_selesai"]


def _snapshot_counts(db) -> dict[str, int]:
    return {
        "prodi": db.scalar(select(func.count(Prodi.id))),
        "kelas": db.scalar(select(func.count(Kelas.id))),
        "dosen": db.scalar(select(func.count(Dosen.id))),
        "mahasiswa": db.scalar(select(func.count(Mahasiswa.id))),
        "mata_kuliah": db.scalar(select(func.count(MataKuliah.id))),
        "periode_edom": db.scalar(select(func.count(PeriodeEdom.id))),
        "kompetensi": db.scalar(select(func.count(Kompetensi.id))),
        "kuesioner": db.scalar(select(func.count(Kuesioner.id))),
        "penugasan": db.scalar(select(func.count(Penugasan.id))),
        "users": db.scalar(select(func.count(User.id))),
    }


def test_seeder_idempotent_and_complete(seeded_env):
    client, Session = seeded_env

    with Session() as db:
        before_counts = _snapshot_counts(db)

        # Jalankan seeder kedua kali untuk memverifikasi idempotensi
        seed_all(db)

        after_counts = _snapshot_counts(db)

        assert before_counts == after_counts
        assert before_counts["prodi"] == 4

        prodi_kodes = set(db.scalars(select(Prodi.kode)))
        assert prodi_kodes == {"TI", "TMJ", "TMD", "RKS"}

        sem_levels = set(db.scalars(select(Kelas.semester_ke)))
        assert any(s % 2 == 1 for s in sem_levels)  # kelas ganjil
        assert any(s % 2 == 0 for s in sem_levels)  # kelas genap

        assert before_counts["dosen"] >= 3
        assert before_counts["mahasiswa"] >= before_counts["kelas"]
        assert before_counts["mata_kuliah"] >= 4
        assert before_counts["periode_edom"] >= 2
        assert before_counts["kompetensi"] == 4
        assert before_counts["kuesioner"] >= 1
        assert before_counts["penugasan"] >= 1

        # Pastikan mahasiswa punya akun login tersinkron
        mhs = db.scalar(select(Mahasiswa).limit(1))
        assert mhs is not None and mhs.kelas_id is not None
        login_res = client.post("/auth/login", json={"username": mhs.nim, "password": "password123"})
        assert login_res.status_code == 200
        assert login_res.json()["role"] == "mahasiswa"

        dsn = db.scalar(select(Dosen).limit(1))
        assert dsn is not None
        login_dsn = client.post("/auth/login", json={"username": dsn.nip, "password": "password123"})
        assert login_dsn.status_code == 200
        assert login_dsn.json()["role"] == "dosen"

    # Pastikan endpoint /periode tetap konsisten setelah seed ulang
    res = client.get("/periode")
    assert res.status_code == 200
    assert len(res.json()) == before_counts["periode_edom"]
