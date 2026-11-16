import itertools

import numpy as np
import pytest

from app.fuzzy.edom_config import HIMPUNAN, KOMPETENSI, LABELS, buat_aturan, get_engine, hitung_fuzzy
from app.fuzzy.mamdani import trapmf


def skor(v):
    return {k: v for k in KOMPETENSI}


def test_trapmf_bentuk():
    assert trapmf(1, 1, 1, 2, 3) == 1  # bahu kiri
    assert trapmf(2.5, 1, 1, 2, 3) == pytest.approx(0.5)
    assert trapmf(3, 2, 3, 3, 4) == 1  # segitiga
    assert trapmf(3.5, 2, 3, 3, 4) == pytest.approx(0.5)
    assert trapmf(5, 3, 4, 5, 5) == 1  # bahu kanan
    assert trapmf(2, 3, 4, 5, 5) == 0


def test_himpunan_membentuk_partisi_1_sampai_5():
    for x in np.linspace(1, 5, 81):
        total = sum(trapmf(x, *HIMPUNAN[l]) for l in LABELS)
        assert total == pytest.approx(1.0)


def test_basis_aturan_lengkap_81():
    rules = buat_aturan()
    assert len(rules) == 81
    assert len({tuple(r.antecedent) for r in rules}) == 81


def test_aturan_monoton():
    level = {l: i for i, l in enumerate(LABELS)}
    rules = {tuple(l for _, l in r.antecedent): level[r.consequent] for r in buat_aturan()}
    for combo, out in rules.items():
        for i in range(4):
            if level[combo[i]] < 2:
                naik = list(combo)
                naik[i] = LABELS[level[combo[i]] + 1]
                assert rules[tuple(naik)] >= out


@pytest.mark.parametrize(
    "nilai,label,kode",
    [(1, "Kurang", 1), (2, "Kurang", 1), (3, "Cukup", 3), (4, "Baik", 4), (5, "Baik", 4)],
)
def test_skor_seragam(nilai, label, kode):
    r = hitung_fuzzy(skor(nilai))
    assert r["label"] == label and r["klaster"] == kode


def test_klaster_tidak_turun_saat_satu_kompetensi_naik():
    """Yang dijamin monoton adalah klaster. Skor centroid boleh bergoyang sangat kecil
    di dalam satu klaster (efek pemotongan himpunan pada defuzzifikasi centroid)."""
    urut = {l: i for i, l in enumerate(LABELS)}
    for base, var in itertools.product((1.0, 2.0, 3.0, 4.0, 5.0), KOMPETENSI):
        prev_l, prev_z = -1, 0.0
        for x in np.linspace(1, 5, 41):
            r = hitung_fuzzy({**skor(base), var: float(x)})
            assert urut[r["label"]] >= prev_l
            assert r["skor_fuzzy"] >= prev_z - 0.05
            prev_l, prev_z = urut[r["label"]], r["skor_fuzzy"]


def test_semua_kombinasi_menghasilkan_klaster_valid():
    for combo in itertools.product([1, 2, 3, 4, 5], repeat=4):
        r = hitung_fuzzy(dict(zip(KOMPETENSI, map(float, combo))))
        assert r["klaster"] in (1, 3, 4)
        assert 1 <= r["skor_fuzzy"] <= 5


def test_contoh_campuran():
    # Aturan berbasis rata-rata level: satu kompetensi lemah di antara tiga yang baik
    # masih Baik, dua kompetensi lemah menurunkan ke Cukup.
    satu = hitung_fuzzy({"pedagogik": 4.5, "profesional": 4.5, "kepribadian": 4.5, "sosial": 1.5})
    dua = hitung_fuzzy({"pedagogik": 4.5, "profesional": 4.5, "kepribadian": 1.5, "sosial": 1.5})
    assert satu["label"] == "Baik"
    assert dua["label"] == "Cukup"


def test_detail_trace():
    r = hitung_fuzzy({"pedagogik": 3.5, "profesional": 4.0, "kepribadian": 2.5, "sosial": 3.0}, detail=True)
    assert set(r["fuzzifikasi"]) == set(KOMPETENSI)
    assert r["fuzzifikasi"]["pedagogik"]["Cukup"] == pytest.approx(0.5)
    assert r["aturan_aktif"] and r["aturan_aktif"][0]["kekuatan"] >= r["aturan_aktif"][-1]["kekuatan"]


def test_input_tidak_valid():
    with pytest.raises(ValueError):
        get_engine().infer(skor(6))
    with pytest.raises(ValueError):
        get_engine().infer({"pedagogik": 3})
    with pytest.raises(ValueError):
        get_engine().infer(skor(float("nan")))
