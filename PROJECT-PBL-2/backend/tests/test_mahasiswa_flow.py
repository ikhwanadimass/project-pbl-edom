import pytest
from fastapi.testclient import TestClient
from sqlalchemy.orm import sessionmaker

from app.database import get_db, make_engine
from app.main import app
from app.models import Base
from app.seed import seed_all
from app.security import create_access_token

ADMIN = {"X-API-Key": "dev-admin-key"}
SEM = "2026/2027-Ganjil"


def _mhs_headers(nim: str) -> dict[str, str]:
    return {"Authorization": f"Bearer {create_access_token({'sub': nim, 'role': 'mahasiswa'})}"}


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
    engine.dispose()


def test_daftar_penugasan_terfilter_kelas_mahasiswa_dan_kosong_jika_tanpa_kelas(client):
    # Seed sudah membuat penugasan untuk TI-3C, TI-3A, dan TMJ-3A di semester aktif.
    # Mahasiswa 2507411056 terdaftar di kelas TI-3C.
    r = client.get("/penugasan", params={"semester": SEM, "nim": "2507411056"})
    assert r.status_code == 200
    items = r.json()
    assert len(items) >= 1
    assert all(item["kelas"] == "TI-3C" for item in items)
    assert all("sudah_mengisi" in item for item in items)

    # Mahasiswa 2023001 terdaftar di kelas TI-3A.
    r_3a = client.get("/penugasan", params={"semester": SEM, "nim": "2023001"})
    assert r_3a.status_code == 200
    items_3a = r_3a.json()
    assert len(items_3a) >= 1
    assert all(item["kelas"] == "TI-3A" for item in items_3a)

    # NIM yang tidak memiliki data Mahasiswa/Kelas mengembalikan daftar kosong.
    r_unknown = client.get("/penugasan", params={"semester": SEM, "nim": "9999999999"})
    assert r_unknown.status_code == 200
    assert r_unknown.json() == []


def test_daftar_penugasan_override_kelas_eksplisit(client):
    # Tanpa parameter kelas, NIM 2507411056 terfilter ke kelasnya (TI-3C).
    r_default = client.get("/penugasan", params={"semester": SEM, "nim": "2507411056"})
    assert r_default.status_code == 200
    default_items = r_default.json()
    assert len(default_items) >= 1
    assert all(item["kelas"] == "TI-3C" for item in default_items)

    # Dengan parameter kelas eksplisit, filter kelas di-override ke TI-3A.
    r_override = client.get("/penugasan", params={"semester": SEM, "nim": "2507411056", "kelas": "TI-3A"})
    assert r_override.status_code == 200
    override_items = r_override.json()
    assert len(override_items) >= 1
    assert all(item["kelas"] == "TI-3A" for item in override_items)
    assert all("sudah_mengisi" in item for item in override_items)


def test_akses_ditutup_menahan_evaluasi_baru_namun_review_tetap_bisa_dibuka(client):
    nim = "2507411056"
    mhs_headers = _mhs_headers(nim)

    penugasan_list = client.get("/penugasan", params={"semester": SEM, "nim": nim}).json()
    assert len(penugasan_list) >= 1
    pid = penugasan_list[0]["id"]

    # Ambil kuesioner & skala dari API
    kuesioner_resp = client.get(f"/penugasan/{pid}/kuesioner")
    assert kuesioner_resp.status_code == 200
    kuesioner_data = kuesioner_resp.json()
    assert kuesioner_data["skala"] == [
        {"nilai": 1, "label": "Kurang"},
        {"nilai": 2, "label": "Cukup"},
        {"nilai": 3, "label": "Baik"},
    ]
    ids = [p["id"] for k in kuesioner_data["kuesioner"]["kompetensi"] for p in k["pertanyaan"]]

    # Saat akses terbuka, kirim evaluasi berhasil
    assert client.get("/akses").json() == {"terbuka": True}
    r_submit = client.post(
        f"/penugasan/{pid}/evaluasi",
        headers=mhs_headers,
        json={"nim": nim, "saran": "Sangat jelas", "jawaban": [{"pertanyaan_id": i, "nilai": 3} for i in ids]},
    )
    assert r_submit.status_code == 201

    # Admin menutup akses global
    assert client.put("/admin/akses", headers=ADMIN, json={"terbuka": False}).status_code == 200
    assert client.get("/akses").json() == {"terbuka": False}

    # Pengiriman evaluasi baru oleh mahasiswa lain ditolak 403
    nim_lain = "2507411057"
    r_blocked = client.post(
        f"/penugasan/{pid}/evaluasi",
        headers=_mhs_headers(nim_lain),
        json={"nim": nim_lain, "saran": "Telat", "jawaban": [{"pertanyaan_id": i, "nilai": 2} for i in ids]},
    )
    assert r_blocked.status_code == 403

    # Lihat Review untuk evaluasi yang sudah dikirim tetap bisa dibuka dan memuat skala
    r_review = client.get(f"/penugasan/{pid}/evaluasi/{nim}", headers=mhs_headers)
    assert r_review.status_code == 200
    rv = r_review.json()
    assert rv["saran"] == "Sangat jelas"
    assert len(rv["jawaban"]) == len(ids)
    assert rv["skala"] == kuesioner_data["skala"]


def test_endpoint_periode_mengembalikan_jadwal_dan_status_aktif(client):
    r = client.get("/periode")
    assert r.status_code == 200
    items = r.json()
    assert len(items) >= 2
    aktif = [p for p in items if p["is_active"]]
    assert len(aktif) == 1
    assert aktif[0]["semester"] == "2026/2027-Ganjil"
    assert aktif[0]["label"] == "2026/2027 Ganjil"
    assert aktif[0]["tanggal_mulai"] == "2026-11-01"
    assert aktif[0]["tanggal_selesai"] == "2026-12-15"

