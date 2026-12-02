from fastapi.testclient import TestClient

ADMIN = {"X-API-Key": "dev-admin-key"}
SEM = "2026/2027-Ganjil"


def _login(client: TestClient, username: str, password: str = "password123") -> dict:
    res = client.post("/auth/login", json={"username": username, "password": password})
    assert res.status_code == 200, res.text
    return res.json()


def test_e2e_admin_penugasan_mahasiswa_evaluasi_hingga_hasil_dosen(client: TestClient):
    # 1. Admin membuat Penugasan baru untuk Dosen ber-NIP (19800101) di Kelas TI-3C
    r_create = client.post(
        "/admin/penugasan",
        headers=ADMIN,
        json={
            "kelas": "TI-3C",
            "id_dosen": "19800101",
            "nama_dosen": "Dr. Siti Aminah, M.T.",
            "matkul": "Pemrograman Berorientasi Objek",
            "semester": SEM,
        },
    )
    assert r_create.status_code == 201, r_create.text
    penugasan = r_create.json()
    pid = penugasan["id"]
    assert penugasan["total_mhs"] == 2  # 2 mahasiswa terdaftar di TI-3C pada seeder

    # 1b. Saat masih 0 responden, endpoint hasil dosen mengembalikan 200 dengan null agregat/fuzzy
    dosen_login = _login(client, "19800101")
    assert dosen_login["role"] == "dosen"
    assert dosen_login["nama"] == "Dr. Siti Aminah, M.T."
    dosen_headers = {"Authorization": f"Bearer {dosen_login['access_token']}"}

    r_hasil_kosong = client.get("/hasil/dosen/19800101", params={"semester": SEM}, headers=dosen_headers)
    assert r_hasil_kosong.status_code == 200, r_hasil_kosong.text
    hasil_kosong = r_hasil_kosong.json()
    row_kosong = next(m for m in hasil_kosong["per_matkul"] if m["id"] == pid)
    assert row_kosong["responden"] == "0/2"
    assert row_kosong["rata_total"] is None
    assert hasil_kosong["ringkasan"]["rata_total"] is None
    assert hasil_kosong["ringkasan"]["rata_kompetensi"] is None
    assert hasil_kosong["ringkasan"]["fuzzy"] is None

    # Verifikasi login alias dosen1 juga bisa mengakses hasil NIP 19800101
    alias_login = _login(client, "dosen1")
    assert alias_login["role"] == "dosen"
    alias_headers = {"Authorization": f"Bearer {alias_login['access_token']}"}
    r_alias_hasil = client.get("/hasil/dosen/19800101", params={"semester": SEM}, headers=alias_headers)
    assert r_alias_hasil.status_code == 200, r_alias_hasil.text

    # 2. Mahasiswa di kelas terkait (TI-3C) login & melihat penugasan
    mhs_login = _login(client, "2507411056")
    assert mhs_login["role"] == "mahasiswa"
    assert mhs_login["kelas"] == "TI-3C"
    mhs_headers = {"Authorization": f"Bearer {mhs_login['access_token']}"}

    r_list = client.get("/penugasan", params={"semester": SEM, "nim": "2507411056"})
    assert r_list.status_code == 200
    target = next((item for item in r_list.json() if item["id"] == pid), None)
    assert target is not None
    assert target["sudah_mengisi"] is False

    # Mahasiswa dari kelas lain (TI-3A) tidak melihat penugasan kelas TI-3C
    r_other = client.get("/penugasan", params={"semester": SEM, "nim": "2023001"})
    assert r_other.status_code == 200
    assert all(item["id"] != pid for item in r_other.json())

    # 3. Mahasiswa mengambil kuesioner aktif & mengirim evaluasi (semua nilai 5 = Sangat Baik -> 100.0)
    r_q = client.get(f"/penugasan/{pid}/kuesioner")
    assert r_q.status_code == 200
    pertanyaan_ids = [
        q["id"]
        for komp in r_q.json()["kuesioner"]["kompetensi"]
        for q in komp["pertanyaan"]
    ]
    assert len(pertanyaan_ids) > 0

    r_eval = client.post(
        f"/penugasan/{pid}/evaluasi",
        headers=mhs_headers,
        json={
            "nim": "2507411056",
            "saran": "Penyampaian materi sangat jelas",
            "jawaban": [{"pertanyaan_id": qid, "nilai": 5} for qid in pertanyaan_ids],
        },
    )
    assert r_eval.status_code == 201, r_eval.text

    r_list_after = client.get("/penugasan", params={"semester": SEM, "nim": "2507411056"})
    target_after = next(item for item in r_list_after.json() if item["id"] == pid)
    assert target_after["sudah_mengisi"] is True

    # 4. Dosen memeriksa hasil serta Klaster Kinerja fuzzy (Baik)
    r_sem = client.get("/hasil/dosen/19800101/semester", headers=dosen_headers)
    assert r_sem.status_code == 200
    assert SEM in r_sem.json()

    r_hasil = client.get("/hasil/dosen/19800101", params={"semester": SEM}, headers=dosen_headers)
    assert r_hasil.status_code == 200, r_hasil.text
    hasil = r_hasil.json()
    assert hasil["id_dosen"] == "19800101"
    assert hasil["nama_dosen"] == "Dr. Siti Aminah, M.T."

    row_pbo = next(m for m in hasil["per_matkul"] if m["id"] == pid)
    assert row_pbo["responden"] == "1/2"
    assert row_pbo["rata_total"] == 100.0

    assert hasil["ringkasan"]["rata_total"] == 100.0
    for komp in ("pedagogik", "profesional", "kepribadian", "sosial"):
        assert hasil["ringkasan"]["rata_kompetensi"][komp] == 100.0
    assert hasil["ringkasan"]["fuzzy"]["label"] == "Baik"

    # 5. Mahasiswa kedua di kelas TI-3C mengisi dengan nilai 1 (20.0) -> rata-rata menjadi 60.0 (Klaster Cukup)
    mhs2_login = _login(client, "2507411057")
    mhs2_headers = {"Authorization": f"Bearer {mhs2_login['access_token']}"}
    r_eval2 = client.post(
        f"/penugasan/{pid}/evaluasi",
        headers=mhs2_headers,
        json={
            "nim": "2507411057",
            "saran": "Perlu lebih banyak latihan",
            "jawaban": [{"pertanyaan_id": qid, "nilai": 1} for qid in pertanyaan_ids],
        },
    )
    assert r_eval2.status_code == 201, r_eval2.text

    r_hasil2 = client.get("/hasil/dosen/19800101", params={"semester": SEM}, headers=dosen_headers)
    assert r_hasil2.status_code == 200
    hasil2 = r_hasil2.json()
    row_pbo2 = next(m for m in hasil2["per_matkul"] if m["id"] == pid)
    assert row_pbo2["responden"] == "2/2"
    assert row_pbo2["rata_total"] == 60.0
    assert hasil2["ringkasan"]["fuzzy"]["label"] == "Cukup"
