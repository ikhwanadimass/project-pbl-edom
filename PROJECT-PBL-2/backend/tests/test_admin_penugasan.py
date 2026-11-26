import pytest
from fastapi.testclient import TestClient
from sqlalchemy.orm import sessionmaker

from app.database import get_db, make_engine
from app.main import app
from app.models import Base
from app.seed import seed_all
from app.security import create_access_token

ADMIN = {"X-API-Key": "dev-admin-key"}
MAHASISWA = {"Authorization": f"Bearer {create_access_token({'sub': '2507411056', 'role': 'mahasiswa'})}"}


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


def test_admin_master_membutuhkan_api_key_dan_mengembalikan_data_master(client):
    assert client.get("/admin/master").status_code == 401
    assert client.get("/admin/master", headers={"X-API-Key": "salah"}).status_code == 401

    res = client.get("/admin/master", headers=ADMIN)
    assert res.status_code == 200
    data = res.json()

    assert {k["kode"] for k in data["prodi"]} == {"TI", "TMJ", "TMD", "RKS"}

    kelas_by_kode = {k["kode"]: k for k in data["kelas"]}
    assert "TI-3C" in kelas_by_kode
    assert kelas_by_kode["TI-3C"]["jumlah_mahasiswa"] == 2
    assert kelas_by_kode["TI-3C"]["prodi_kode"] == "TI"

    dosen_by_nip = {d["nip"]: d for d in data["dosen"]}
    assert "19750101" in dosen_by_nip
    assert dosen_by_nip["19750101"]["nama"] == "Dr. Budi Santoso, M.Kom."

    mata_kuliah_by_kode = {m["kode"]: m for m in data["mata_kuliah"]}
    assert "IF301" in mata_kuliah_by_kode
    assert mata_kuliah_by_kode["IF301"]["nama"] == "Kecerdasan Buatan"

    assert len(data["periode"]) >= 2
    assert any(p["is_active"] is True and p["semester"] == "2026/2027-Ganjil" for p in data["periode"])


def _cari_penugasan(client: TestClient, penugasan_id: int) -> dict:
    daftar = client.get("/admin/penugasan", headers=ADMIN, params={"semester": "2026/2027-Ganjil"}).json()
    return next(p for p in daftar if p["id"] == penugasan_id)


def test_buat_penugasan_otomatis_hitung_total_mhs_dan_daftar_punya_status_nyata(client):
    # Buat penugasan tanpa total_mhs: kelas TI-3C punya 2 mahasiswa di seeder
    res = client.post(
        "/admin/penugasan",
        headers=ADMIN,
        json={
            "kelas": "TI-3C",
            "id_dosen": "19800101",
            "nama_dosen": "Dr. Siti Aminah, M.T.",
            "matkul": "Basis Data",
            "semester": "2026/2027-Ganjil",
        },
    )
    assert res.status_code == 201, res.text
    created = res.json()
    assert created["id_dosen"] == "19800101"
    assert created["total_mhs"] == 2

    # Cek daftar penugasan menyertakan jumlah_evaluasi, progres_pengisian, dan status nyata
    item = _cari_penugasan(client, created["id"])
    assert item["jumlah_evaluasi"] == 0
    assert item["progres_pengisian"] == "0/2"
    assert item["status"] == "Aktif"

    # Mahasiswa mengisi 1 evaluasi -> progres pengisian menjadi 1/2
    kuesioner = client.get(f"/penugasan/{created['id']}/kuesioner").json()["kuesioner"]
    pertanyaan_ids = [p["id"] for k in kuesioner["kompetensi"] for p in k["pertanyaan"]]
    evaluasi = client.post(
        f"/penugasan/{created['id']}/evaluasi",
        headers=MAHASISWA,
        json={"nim": "2507411056", "jawaban": [{"pertanyaan_id": i, "nilai": 3} for i in pertanyaan_ids]},
    )
    assert evaluasi.status_code == 201, evaluasi.text

    item2 = _cari_penugasan(client, created["id"])
    assert item2["jumlah_evaluasi"] == 1
    assert item2["progres_pengisian"] == "1/2"
    assert item2["status"] == "Aktif"

    # Tutup akses -> status berubah menjadi Ditutup
    assert client.put("/admin/akses", headers=ADMIN, json={"terbuka": False}).status_code == 200
    item3 = _cari_penugasan(client, created["id"])
    assert item3["status"] == "Ditutup"

