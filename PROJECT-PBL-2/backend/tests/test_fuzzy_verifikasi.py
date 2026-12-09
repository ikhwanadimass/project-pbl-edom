"""Verifikasi otomatis 30 kasus uji Mamdani: integral kontinu analitik vs. seam publik `hitung_fuzzy`."""
import pytest

from app.fuzzy.edom_config import hitung_fuzzy
from tests.fuzzy_verifikasi_ref import (
    DATASET_30_KASUS,
    KasusUji,
    hitung_fuzzy_kontinu,
    ringkasan_metrik,
)

# Batas toleransi selisih numerik akibat diskretisasi 201 titik (step = 0.5 pada domain 0..100).
TOLERANSI_PER_KASUS = 0.5
TOLERANSI_MAE = 0.25
TOLERANSI_RMSE = 0.30


def test_komposisi_dataset_30_kasus():
    assert len(DATASET_30_KASUS) == 30
    assert len({k.kode for k in DATASET_30_KASUS}) == 30

    tegas = [k for k in DATASET_30_KASUS if k.kategori == "tegas"]
    tumpang_tindih = [k for k in DATASET_30_KASUS if k.kategori == "tumpang_tindih"]
    batas = [k for k in DATASET_30_KASUS if k.kategori == "batas"]

    assert len(tegas) == 10
    assert len(tumpang_tindih) == 14
    assert len(batas) == 6

    for k in tegas:
        assert hitung_fuzzy_kontinu(k.skor).aturan_aktif_count == 1

    for k in tumpang_tindih:
        aktif = hitung_fuzzy_kontinu(k.skor).aturan_aktif_count
        assert 2 <= aktif <= 16

    nilai_batas = {v for k in batas for v in k.skor.values()}
    assert {0.0, 40.0, 55.0, 65.0, 80.0, 100.0}.issubset(nilai_batas)


def test_referensi_kontinu_nilai_analitik_diketahui():
    # Kurang penuh (0,0,40,55): luas = 40 + 7.5 = 47.5, momen = 800 + 337.5 = 1137.5
    kurang = hitung_fuzzy_kontinu({"pedagogik": 20, "profesional": 20, "kepribadian": 20, "sosial": 20})
    assert kurang.total_luas == pytest.approx(47.5)
    assert kurang.total_momen == pytest.approx(1137.5)
    assert kurang.centroid == pytest.approx(1137.5 / 47.5)
    assert (kurang.label, kurang.klaster) == ("Kurang", 1)

    # Cukup penuh (40,55,65,80): simetris di x = 60
    cukup = hitung_fuzzy_kontinu({"pedagogik": 60, "profesional": 60, "kepribadian": 60, "sosial": 60})
    assert cukup.total_luas == pytest.approx(25.0)
    assert cukup.centroid == pytest.approx(60.0)
    assert (cukup.label, cukup.klaster) == ("Cukup", 3)

    # Baik penuh (65,80,100,100): luas = 7.5 + 20 = 27.5, momen = 562.5 + 1800 = 2362.5
    baik = hitung_fuzzy_kontinu({"pedagogik": 90, "profesional": 90, "kepribadian": 90, "sosial": 90})
    assert baik.total_luas == pytest.approx(27.5)
    assert baik.total_momen == pytest.approx(2362.5)
    assert baik.centroid == pytest.approx(2362.5 / 27.5)
    assert (baik.label, baik.klaster) == ("Baik", 4)


@pytest.mark.parametrize("kasus", DATASET_30_KASUS, ids=lambda k: k.kode)
def test_verifikasi_30_kasus_terhadap_integral_kontinu(kasus: KasusUji):
    app_res = hitung_fuzzy(kasus.skor)
    kont_res = hitung_fuzzy_kontinu(kasus.skor)

    assert app_res["label"] == kont_res.label, (
        f"{kasus.kode} ({kasus.deskripsi}): label aplikasi {app_res['label']} != kontinu {kont_res.label}"
    )
    assert app_res["klaster"] == kont_res.klaster, (
        f"{kasus.kode} ({kasus.deskripsi}): klaster aplikasi {app_res['klaster']} != kontinu {kont_res.klaster}"
    )

    selisih = abs(app_res["skor_fuzzy"] - kont_res.centroid)
    assert selisih <= TOLERANSI_PER_KASUS, (
        f"{kasus.kode}: selisih {selisih:.4f} melebihi toleransi {TOLERANSI_PER_KASUS}"
    )


def test_ringkasan_metrik_keseluruhan_30_kasus():
    selisih_list = []
    kecocokan_label = 0
    kecocokan_klaster = 0

    for kasus in DATASET_30_KASUS:
        app_res = hitung_fuzzy(kasus.skor)
        kont_res = hitung_fuzzy_kontinu(kasus.skor)
        if app_res["label"] == kont_res.label:
            kecocokan_label += 1
        if app_res["klaster"] == kont_res.klaster:
            kecocokan_klaster += 1
        selisih_list.append(abs(app_res["skor_fuzzy"] - kont_res.centroid))

    metrik = ringkasan_metrik(selisih_list)
    assert kecocokan_label == 30
    assert kecocokan_klaster == 30
    assert metrik["max_diff"] <= TOLERANSI_PER_KASUS
    assert metrik["mae"] <= TOLERANSI_MAE
    assert metrik["rmse"] <= TOLERANSI_RMSE
