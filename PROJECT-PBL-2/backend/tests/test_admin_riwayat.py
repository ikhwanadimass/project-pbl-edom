from fastapi.testclient import TestClient
from sqlalchemy import select

from app.models import Mahasiswa, Penugasan
from app.security import create_access_token

ADMIN = {"X-API-Key": "dev-admin-key"}
SEM = "2026/2027-Ganjil"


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


def test_riwayat_requires_admin_api_key_and_returns_mahasiswa_list(env):
    client, Session = env

    assert client.get("/admin/riwayat").status_code == 401
    assert client.get("/admin/riwayat", headers={"X-API-Key": "salah"}).status_code == 401

    res = client.get("/admin/riwayat", headers=ADMIN, params={"semester": SEM})
    assert res.status_code == 200
    data = res.json()
    assert data["semester"] == SEM

    with Session() as db:
        total_mhs = len(list(db.scalars(select(Mahasiswa))))

    assert len(data["mahasiswa"]) == total_mhs
    sample = next(m for m in data["mahasiswa"] if m["nim"] == "2507411056")
    assert sample["prodi_kode"] == "TI"
    assert sample["kelas"] == "TI-3C"
    assert sample["terisi"] == 0
    assert sample["total_penugasan"] == 1
    assert sample["status"] == "Belum (0/1)"


def test_riwayat_transisi_belum_sebagian_lengkap(env):
    client, Session = env

    # Tambah penugasan kedua untuk TI-3C pada semester aktif.
    res_new = client.post(
        "/admin/penugasan",
        headers=ADMIN,
        json={
            "kelas": "TI-3C",
            "id_dosen": "19800101",
            "matkul": "Basis Data",
            "semester": SEM,
        },
    )
    assert res_new.status_code == 201, res_new.text

    with Session() as db:
        ti3c_pids = [
            p.id
            for p in db.scalars(
                select(Penugasan).where(Penugasan.kelas == "TI-3C", Penugasan.semester == SEM).order_by(Penugasan.id)
            )
        ]
    assert len(ti3c_pids) == 2

    # 1) Belum (0/2) untuk TI-3C dan Belum (0/0) untuk kelas tanpa penugasan (mis. TMD-1A).
    before = client.get("/admin/riwayat", headers=ADMIN).json()
    assert before["semester"] == SEM
    by_nim_before = {m["nim"]: m for m in before["mahasiswa"]}
    assert by_nim_before["2507411056"]["terisi"] == 0
    assert by_nim_before["2507411056"]["total_penugasan"] == 2
    assert by_nim_before["2507411056"]["status_kategori"] == "Belum"
    assert by_nim_before["2507411056"]["status"] == "Belum (0/2)"

    tmd_mhs = next(m for m in before["mahasiswa"] if m["prodi_kode"] == "TMD")
    assert tmd_mhs["total_penugasan"] == 0
    assert tmd_mhs["status_kategori"] == "Belum"
    assert tmd_mhs["status"] == "Belum (0/0)"

    # 2) Isi 1 dari 2 penugasan -> Sebagian (1/2).
    _submit_evaluasi(client, ti3c_pids[0], "2507411056")
    mid = client.get("/admin/riwayat", headers=ADMIN, params={"semester": SEM}).json()
    by_nim_mid = {m["nim"]: m for m in mid["mahasiswa"]}
    assert by_nim_mid["2507411056"]["terisi"] == 1
    assert by_nim_mid["2507411056"]["total_penugasan"] == 2
    assert by_nim_mid["2507411056"]["status_kategori"] == "Sebagian"
    assert by_nim_mid["2507411056"]["status"] == "Sebagian (1/2)"

    # 3) Isi penugasan kedua -> Lengkap (2/2).
    _submit_evaluasi(client, ti3c_pids[1], "2507411056")
    after = client.get("/admin/riwayat", headers=ADMIN, params={"semester": SEM}).json()
    by_nim_after = {m["nim"]: m for m in after["mahasiswa"]}
    assert by_nim_after["2507411056"]["terisi"] == 2
    assert by_nim_after["2507411056"]["total_penugasan"] == 2
    assert by_nim_after["2507411056"]["status_kategori"] == "Lengkap"
    assert by_nim_after["2507411056"]["status"] == "Lengkap (2/2)"

    # 4) Semester lain tetap 0/0 dan tidak tercampur.
    genap = client.get("/admin/riwayat", headers=ADMIN, params={"semester": "2026/2027-Genap"}).json()
    by_nim_genap = {m["nim"]: m for m in genap["mahasiswa"]}
    assert by_nim_genap["2507411056"]["terisi"] == 0
    assert by_nim_genap["2507411056"]["total_penugasan"] == 0
    assert by_nim_genap["2507411056"]["status"] == "Belum (0/0)"


def test_riwayat_filter_server_side_prodi_kelas_dan_q(env):
    client, _ = env

    # Filter prodi (case-insensitive)
    res_prodi = client.get("/admin/riwayat", headers=ADMIN, params={"semester": SEM, "prodi": "tmj"})
    assert res_prodi.status_code == 200
    mhs_prodi = res_prodi.json()["mahasiswa"]
    assert len(mhs_prodi) > 0
    assert all(m["prodi_kode"] == "TMJ" for m in mhs_prodi)

    # Filter kelas (case-insensitive)
    res_kelas = client.get("/admin/riwayat", headers=ADMIN, params={"semester": SEM, "kelas": "ti-3c"})
    assert res_kelas.status_code == 200
    mhs_kelas = res_kelas.json()["mahasiswa"]
    assert len(mhs_kelas) > 0
    assert all(m["kelas"] == "TI-3C" for m in mhs_kelas)

    # Filter q berdasarkan nama (case-insensitive substring)
    res_q_nama = client.get("/admin/riwayat", headers=ADMIN, params={"semester": SEM, "q": "danar"})
    assert res_q_nama.status_code == 200
    mhs_q_nama = res_q_nama.json()["mahasiswa"]
    assert len(mhs_q_nama) == 1
    assert mhs_q_nama[0]["nim"] == "2507411056"

    # Filter q berdasarkan NIM + kombinasi kelas
    res_q_nim = client.get(
        "/admin/riwayat",
        headers=ADMIN,
        params={"semester": SEM, "kelas": "TI-3C", "q": "2507411056"},
    )
    assert res_q_nim.status_code == 200
    mhs_q_nim = res_q_nim.json()["mahasiswa"]
    assert len(mhs_q_nim) == 1
    assert mhs_q_nim[0]["nim"] == "2507411056"

    # Kombinasi yang tidak cocok mengembalikan daftar kosong
    res_empty = client.get(
        "/admin/riwayat",
        headers=ADMIN,
        params={"semester": SEM, "prodi": "RKS", "q": "Danar"},
    )
    assert res_empty.status_code == 200
    assert res_empty.json()["mahasiswa"] == []
