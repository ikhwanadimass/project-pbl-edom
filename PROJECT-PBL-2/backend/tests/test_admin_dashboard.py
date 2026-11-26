import pytest
from fastapi.testclient import TestClient
from sqlalchemy import select
from sqlalchemy.orm import sessionmaker

from app.database import get_db, make_engine
from app.main import app
from app.models import Base, Kelas, Mahasiswa, Penugasan, Prodi
from app.security import create_access_token
from app.seed import seed_all

ADMIN = {"X-API-Key": "dev-admin-key"}
SEM = "2026/2027-Ganjil"


@pytest.fixture()
def env():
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


def _submit_evaluasi(client: TestClient, pid: int, nim: str, nilai: int = 3) -> None:
    headers = {"Authorization": f"Bearer {create_access_token({'sub': nim, 'role': 'mahasiswa'})}"}
    q = client.get(f"/penugasan/{pid}/kuesioner").json()["kuesioner"]
    ids = [p["id"] for k in q["kompetensi"] for p in k["pertanyaan"]]
    res = client.post(
        f"/penugasan/{pid}/evaluasi",
        headers=headers,
        json={"nim": nim, "saran": "baik", "jawaban": [{"pertanyaan_id": i, "nilai": nilai} for i in ids]},
    )
    assert res.status_code == 201, res.text


def test_dashboard_requires_admin_api_key_and_returns_kpi_per_prodi(env):
    client, Session = env

    assert client.get("/admin/dashboard").status_code == 401
    assert client.get("/admin/dashboard", headers={"X-API-Key": "salah"}).status_code == 401

    res = client.get("/admin/dashboard", headers=ADMIN, params={"semester": SEM})
    assert res.status_code == 200
    data = res.json()

    assert data["semester"] == SEM
    assert data["akses_terbuka"] is True

    with Session() as db:
        total_mhs = len(list(db.scalars(select(Mahasiswa))))
        prodi_kodes = sorted(db.scalars(select(Prodi.kode)))

    assert data["total_mahasiswa"] == total_mhs
    assert data["sudah_tuntas"] == 0
    assert data["belum_tuntas"] == total_mhs
    assert data["sudah_tuntas"] + data["belum_tuntas"] == data["total_mahasiswa"]

    per_prodi = {p["kode"]: p for p in data["per_prodi"]}
    assert sorted(per_prodi.keys()) == prodi_kodes
    assert sum(p["total"] for p in data["per_prodi"]) == total_mhs
    assert sum(p["sudah"] for p in data["per_prodi"]) == 0
    assert sum(p["belum"] for p in data["per_prodi"]) == total_mhs
    assert len(data["mahasiswa_belum_tuntas"]) == total_mhs


def test_dashboard_progres_evaluasi_dan_kelas_tanpa_penugasan(env):
    client, Session = env

    # Tambah penugasan kedua untuk kelas TI-3C agar mahasiswa TI-3C wajib mengisi 2 evaluasi.
    res_new = client.post(
        "/admin/penugasan",
        headers=ADMIN,
        json={
            "kelas": "TI-3C",
            "id_dosen": "19800101",
            "nama_dosen": "Dr. Siti Aminah, M.T.",
            "matkul": "Basis Data",
            "semester": SEM,
            "total_mhs": 2,
        },
    )
    assert res_new.status_code == 201

    with Session() as db:
        ti3c_pids = [
            p.id
            for p in db.scalars(
                select(Penugasan).where(Penugasan.kelas == "TI-3C", Penugasan.semester == SEM).order_by(Penugasan.id)
            )
        ]
    assert len(ti3c_pids) == 2

    # Sebelum mengisi: TMD dan RKS (0 penugasan) tidak boleh menggelembungkan hitungan tuntas.
    before = client.get("/admin/dashboard", headers=ADMIN, params={"semester": SEM}).json()
    per_prodi_before = {p["kode"]: p for p in before["per_prodi"]}
    assert per_prodi_before["TMD"]["sudah"] == 0
    assert per_prodi_before["RKS"]["sudah"] == 0

    mhs_before = {m["nim"]: m for m in before["mahasiswa_belum_tuntas"]}
    assert mhs_before["2507411056"]["terisi"] == 0
    assert mhs_before["2507411056"]["total_penugasan"] == 2
    assert mhs_before["2507411056"]["status"] == "Belum (0/2)"
    # Mahasiswa di kelas tanpa penugasan (mis. TMD-3A) berstatus Belum Ada Penugasan (0/0)
    tmd_mhs = [m for m in before["mahasiswa_belum_tuntas"] if m["prodi_kode"] == "TMD"]
    assert tmd_mhs and all(m["status"] == "Belum Ada Penugasan (0/0)" for m in tmd_mhs)

    # Isi 1 dari 2 penugasan -> belum tuntas (progres Sebagian 1/2).
    _submit_evaluasi(client, ti3c_pids[0], "2507411056")
    mid = client.get("/admin/dashboard", headers=ADMIN).json()
    assert mid["semester"] == SEM
    assert mid["sudah_tuntas"] == 0
    mhs_mid = {m["nim"]: m for m in mid["mahasiswa_belum_tuntas"]}
    assert mhs_mid["2507411056"]["terisi"] == 1
    assert mhs_mid["2507411056"]["total_penugasan"] == 2
    assert mhs_mid["2507411056"]["status"] == "Sebagian (1/2)"

    # Isi penugasan kedua -> tuntas penuh, hilang dari daftar belum tuntas, TI sudah +1.
    _submit_evaluasi(client, ti3c_pids[1], "2507411056")
    assert client.put("/admin/akses", headers=ADMIN, json={"terbuka": False}).status_code == 200

    after = client.get("/admin/dashboard", headers=ADMIN, params={"semester": SEM}).json()
    assert after["akses_terbuka"] is False
    assert after["sudah_tuntas"] == 1
    assert after["belum_tuntas"] == after["total_mahasiswa"] - 1

    per_prodi_after = {p["kode"]: p for p in after["per_prodi"]}
    assert per_prodi_after["TI"]["sudah"] == 1
    assert per_prodi_after["TI"]["belum"] == per_prodi_before["TI"]["belum"] - 1
    assert per_prodi_after["TMD"]["sudah"] == 0
    assert per_prodi_after["RKS"]["sudah"] == 0

    nims_after = {m["nim"] for m in after["mahasiswa_belum_tuntas"]}
    assert "2507411056" not in nims_after
    assert "2507411057" in nims_after
