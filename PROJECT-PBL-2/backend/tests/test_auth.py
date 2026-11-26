import pytest
from fastapi.testclient import TestClient
from sqlalchemy.orm import sessionmaker

from app.database import get_db, make_engine
from app.main import app
from app.models import Base
from app.seed import seed_all


@pytest.fixture()
def client():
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
    yield TestClient(app)
    app.dependency_overrides.clear()


def test_login_success(client):
    response = client.post(
        "/auth/login",
        json={"username": "admin", "password": "password123"}
    )
    assert response.status_code == 200
    data = response.json()
    assert "access_token" in data
    assert data["role"] == "admin"
    assert data["nim_nip"] == "ADMIN01"
    assert data["nama"] == "Administrator EDOM"
    assert data["kelas"] is None


def test_login_dosen_returns_real_name_and_null_kelas(client):
    for username in ("19800101", "dosen1"):
        response = client.post(
            "/auth/login",
            json={"username": username, "password": "password123"},
        )
        assert response.status_code == 200
        data = response.json()
        assert data["role"] == "dosen"
        assert data["nim_nip"] == "19800101"
        assert data["nama"] == "Dr. Siti Aminah, M.T."
        assert data["kelas"] is None


def test_login_mahasiswa_returns_real_name_and_kelas(client):
    cases = [
        ("2507411056", "2507411056", "Danar Gading", "TI-3C"),
        ("mhs1", "2023001", "Bima Pratama", "TI-3A"),
    ]
    for username, expected_nim, expected_nama, expected_kelas in cases:
        response = client.post(
            "/auth/login",
            json={"username": username, "password": "password123"},
        )
        assert response.status_code == 200
        data = response.json()
        assert data["role"] == "mahasiswa"
        assert data["nim_nip"] == expected_nim
        assert data["nama"] == expected_nama
        assert data["kelas"] == expected_kelas


def test_login_invalid_credentials(client):
    response = client.post(
        "/auth/login",
        json={"username": "admin", "password": "wrongpassword"}
    )
    assert response.status_code == 401
