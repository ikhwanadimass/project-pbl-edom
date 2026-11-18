import pytest
from fastapi.testclient import TestClient
from sqlalchemy.orm import sessionmaker

from app.database import get_db, make_engine
from app.main import app
from app.models import Base
from app.seed import seed_all
from app.security import create_access_token

ADMIN = {"X-API-Key": "dev-admin-key"}
MAHASISWA = {"Authorization": f"Bearer {create_access_token({'sub': '2507411001', 'role': 'mahasiswa'})}"}
DOSEN = {"Authorization": f"Bearer {create_access_token({'sub': '197501', 'role': 'dosen'})}"}
SEM = "2026/2027-Ganjil"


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


def buat_penugasan(c, semester=SEM, total=3, matkul="Kecerdasan Buatan"):
    r = c.post(
        "/admin/penugasan",
        headers=ADMIN,
        json={"kelas": "TI-3C", "id_dosen": "197501", "nama_dosen": "Dr. Budi", "matkul": matkul,
              "semester": semester, "total_mhs": total},
    )
    assert r.status_code == 201, r.text
    return r.json()["id"]


def jawab(c, pid, nim, nilai):
    q = c.get(f"/penugasan/{pid}/kuesioner").json()["kuesioner"]
    ids = [p["id"] for k in q["kompetensi"] for p in k["pertanyaan"]]
    return c.post(
        f"/penugasan/{pid}/evaluasi",
        headers=MAHASISWA,
        json={"nim": nim, "saran": "mantap", "jawaban": [{"pertanyaan_id": i, "nilai": nilai} for i in ids]},
    )


def test_kuesioner_awal_27_butir(client):
    pid = buat_penugasan(client)
    q = client.get(f"/penugasan/{pid}/kuesioner").json()["kuesioner"]
    jumlah = {k["kode"]: len(k["pertanyaan"]) for k in q["kompetensi"]}
    assert jumlah == {"pedagogik": 9, "profesional": 8, "kepribadian": 6, "sosial": 4}
    assert q["jumlah_pertanyaan"] == 27


def test_alur_pengisian_dan_hasil(client):
    pid = buat_penugasan(client)
    assert jawab(client, pid, "2507411001", 3).status_code == 201
    assert jawab(client, pid, "2507411002", 3).status_code == 201
    assert jawab(client, pid, "2507411003", 1).status_code == 201

    h = client.get(f"/hasil/penugasan/{pid}", headers=DOSEN).json()
    assert h["responden"] == "3/3"
    assert h["distribusi_klaster"] == {"Kurang": 1, "Cukup": 0, "Baik": 2}
    assert h["rata_kompetensi"]["pedagogik"] == pytest.approx(2.33, abs=0.01)
    assert h["fuzzy"]["label"] == "Cukup"

    d = client.get("/hasil/dosen/197501", headers=DOSEN, params={"semester": "2026/2027 - Ganjil"}).json()
    assert d["nama_dosen"] == "Dr. Budi"
    assert d["ringkasan"]["jumlah_responden"] == 3
    assert len(d["per_matkul"]) == 1
    assert "nim" not in str(d).lower()  # NIM tidak bocor ke dosen

    s = client.get("/penugasan", params={"semester": SEM, "nim": "2507411001"}).json()
    assert s[0]["sudah_mengisi"] is True
    s = client.get("/penugasan", params={"semester": SEM, "nim": "9999999"}).json()
    assert s[0]["sudah_mengisi"] is False

    rv = client.get(f"/penugasan/{pid}/evaluasi/2507411001", headers=MAHASISWA).json()
    assert len(rv["jawaban"]) == 27 and rv["saran"] == "mantap"


def test_duplikat_dan_jawaban_tidak_lengkap(client):
    pid = buat_penugasan(client)
    assert jawab(client, pid, "2507411001", 3).status_code == 201
    assert jawab(client, pid, "2507411001", 3).status_code == 409

    q = client.get(f"/penugasan/{pid}/kuesioner").json()["kuesioner"]
    ids = [p["id"] for k in q["kompetensi"] for p in k["pertanyaan"]][:-2]
    r = client.post(f"/penugasan/{pid}/evaluasi",
                    headers=MAHASISWA,
                    json={"nim": "2507411009", "jawaban": [{"pertanyaan_id": i, "nilai": 3} for i in ids]})
    assert r.status_code == 422
    assert r.json()["detail"]["belum_dijawab_nomor"] == [26, 27]

    r = client.post(f"/penugasan/{pid}/evaluasi",
                    headers=MAHASISWA,
                    json={"nim": "2507411009", "jawaban": [{"pertanyaan_id": ids[0], "nilai": 6}]})
    assert r.status_code == 422


def test_akses_ditutup(client):
    pid = buat_penugasan(client)
    assert client.put("/admin/akses", headers=ADMIN, json={"terbuka": False}).status_code == 200
    assert client.get("/akses").json() == {"terbuka": False}
    assert jawab(client, pid, "2507411001", 3).status_code == 403
    client.put("/admin/akses", headers=ADMIN, json={"terbuka": True})
    assert jawab(client, pid, "2507411001", 3).status_code == 201


def test_admin_butuh_api_key(client):
    assert client.get("/admin/kuesioner").status_code == 401
    assert client.get("/admin/kuesioner", headers={"X-API-Key": "salah"}).status_code == 401
    assert client.get("/admin/kuesioner", headers=ADMIN).status_code == 200
    assert client.get("/hasil/ringkasan", params={"semester": SEM}).status_code == 401


def test_endpoint_sensitif_membutuhkan_bearer(client):
    pid = buat_penugasan(client)
    assert client.post(
        f"/penugasan/{pid}/evaluasi",
        json={"nim": "2507411001", "jawaban": []},
    ).status_code == 401
    assert client.get(f"/hasil/penugasan/{pid}").status_code == 401


def test_pertanyaan_dinamis_per_semester(client):
    pid = buat_penugasan(client)
    assert jawab(client, pid, "2507411001", 3).status_code == 201

    lama = client.get("/admin/kuesioner", headers=ADMIN).json()[0]
    assert lama["terkunci"] is True
    # kuesioner yang sudah punya responden tidak boleh diubah
    r = client.post(f"/admin/kuesioner/{lama['id']}/pertanyaan", headers=ADMIN,
                    json={"kompetensi_kode": "sosial", "teks": "Pertanyaan baru yang tidak boleh masuk"})
    assert r.status_code == 409

    # semester berikutnya: salin, ubah, aktifkan
    baru = client.post("/admin/kuesioner", headers=ADMIN,
                       json={"semester": "2027/2028-Ganjil", "salin_dari_id": lama["id"]}).json()
    assert baru["jumlah_pertanyaan"] == 27 and baru["status"] == "draft"
    r = client.post(f"/admin/kuesioner/{baru['id']}/pertanyaan", headers=ADMIN,
                    json={"kompetensi_kode": "sosial", "teks": "Kemampuan berkolaborasi dengan mahasiswa"})
    assert r.status_code == 201
    pid_hapus = baru["kompetensi"][0]["pertanyaan"][0]["id"]
    assert client.delete(f"/admin/pertanyaan/{pid_hapus}", headers=ADMIN).status_code == 204
    r = client.put(f"/admin/pertanyaan/{r.json()['id']}", headers=ADMIN, json={"teks": "Kemampuan bekerja sama dengan mahasiswa"})
    assert r.status_code == 200
    assert client.post(f"/admin/kuesioner/{baru['id']}/aktifkan", headers=ADMIN).status_code == 200

    pid2 = buat_penugasan(client, semester="2027/2028-Ganjil", matkul="Basis Data")
    q = client.get(f"/penugasan/{pid2}/kuesioner").json()["kuesioner"]
    assert q["jumlah_pertanyaan"] == 27  # 27 - 1 dihapus + 1 ditambah
    assert q["id"] == baru["id"]
    # id pertanyaan semester lama ditolak untuk semester baru
    old_ids = [p["id"] for k in client.get(f"/penugasan/{pid}/kuesioner").json()["kuesioner"]["kompetensi"] for p in k["pertanyaan"]]
    r = client.post(f"/penugasan/{pid2}/evaluasi",
                    headers=MAHASISWA,
                    json={"nim": "2507411001", "jawaban": [{"pertanyaan_id": i, "nilai": 3} for i in old_ids]})
    assert r.status_code == 422
    assert jawab(client, pid2, "2507411001", 3).status_code == 201

    # kuesioner lama jadi arsip, hasil semester lama tetap utuh
    status = {k["semester"]: k["status"] for k in client.get("/admin/kuesioner", headers=ADMIN).json()}
    assert status[SEM] == "aktif" and status["2027/2028-Ganjil"] == "aktif"
    assert client.get(f"/hasil/penugasan/{pid}", headers=DOSEN).json()["jumlah_responden"] == 1


def test_aktif_wajib_punya_semua_kompetensi(client):
    k = client.post("/admin/kuesioner", headers=ADMIN, json={"semester": "2028/2029-Genap"}).json()
    assert client.post(f"/admin/kuesioner/{k['id']}/aktifkan", headers=ADMIN).status_code == 409


def test_semester_tidak_valid(client):
    r = client.get("/penugasan", params={"semester": "2026-Ganjil"})
    assert r.status_code == 422
    r = client.post("/admin/penugasan", headers=ADMIN,
                    json={"kelas": "TI-3C", "id_dosen": "1", "nama_dosen": "X", "matkul": "Y",
                          "semester": "2026/2028-Ganjil", "total_mhs": 3})
    assert r.status_code == 422


def test_endpoint_fuzzy(client):
    r = client.post("/fuzzy/hitung", json={"skor": {"pedagogik": 3.0, "profesional": 2.8, "kepribadian": 3.0, "sosial": 2.9}})
    assert r.status_code == 200 and r.json()["label"] == "Baik"
    assert client.post("/fuzzy/hitung", json={"skor": {"pedagogik": 4}}).status_code == 422
    assert len(client.get("/fuzzy/aturan").json()) == 81
    assert client.get("/fuzzy/config").json()["klaster_kode"] == {"Kurang": 1, "Cukup": 3, "Baik": 4}
