"""Dataset 30 kasus uji sintetis dan kalkulator integral kontinu eksak Mamdani.

Digunakan sebagai referensi teoretis di sisi pengujian untuk memverifikasi keluaran
mesin inferensi diskret (201 titik) tanpa mengubah kode produksi.
"""
from dataclasses import dataclass
from itertools import product
from math import sqrt


KOMPETENSI = ("pedagogik", "profesional", "kepribadian", "sosial")
LABELS = ("Kurang", "Cukup", "Baik")
KLASTER_KODE = {"Kurang": 1, "Cukup": 3, "Baik": 4}
_LEVEL = {"Kurang": 1, "Cukup": 2, "Baik": 3}

HIMPUNAN = {
    "Kurang": (0.0, 0.0, 40.0, 55.0),
    "Cukup": (40.0, 55.0, 65.0, 80.0),
    "Baik": (65.0, 80.0, 100.0, 100.0),
}


@dataclass(frozen=True)
class KasusUji:
    kode: str
    kategori: str  # "tegas", "tumpang_tindih", "batas"
    deskripsi: str
    skor: dict[str, float]


def _kasus(kode: str, kategori: str, deskripsi: str, ped: float, pro: float, kep: float, sos: float) -> KasusUji:
    return KasusUji(
        kode=kode,
        kategori=kategori,
        deskripsi=deskripsi,
        skor={
            "pedagogik": float(ped),
            "profesional": float(pro),
            "kepribadian": float(kep),
            "sosial": float(sos),
        },
    )


# 30 kasus uji deterministik: 10 tegas, 14 zona tumpang tindih (40-55 & 65-80), 6 batas/ekstrem.
DATASET_30_KASUS: tuple[KasusUji, ...] = (
    # --- 10 Kasus Tegas (1 aturan aktif, termasuk skenario campuran) ---
    _kasus("K01", "tegas", "Semua Kurang (inti)", 20, 20, 20, 20),
    _kasus("K02", "tegas", "Semua Cukup (inti)", 60, 60, 60, 60),
    _kasus("K03", "tegas", "Semua Baik (inti)", 90, 90, 90, 90),
    _kasus("K04", "tegas", "3 Kurang + 1 Cukup", 25, 30, 35, 60),
    _kasus("K05", "tegas", "2 Kurang + 2 Cukup", 30, 30, 60, 60),
    _kasus("K06", "tegas", "Campuran 3 Baik + 1 Kurang", 90, 90, 90, 20),
    _kasus("K07", "tegas", "Campuran 2 Baik + 2 Kurang", 90, 90, 20, 20),
    _kasus("K08", "tegas", "3 Baik + 1 Cukup", 85, 95, 90, 60),
    _kasus("K09", "tegas", "2 Baik + 2 Cukup", 85, 90, 58, 62),
    _kasus("K10", "tegas", "Campuran 1 Baik + 2 Cukup + 1 Kurang", 90, 60, 60, 25),
    # --- 14 Kasus Zona Tumpang Tindih (40-55 dan 65-80, 2-16 aturan aktif) ---
    _kasus("K11", "tumpang_tindih", "1 variabel di 40-55 (2 aturan aktif)", 47.5, 60, 60, 60),
    _kasus("K12", "tumpang_tindih", "1 variabel di 65-80 (2 aturan aktif)", 72.5, 90, 90, 90),
    _kasus("K13", "tumpang_tindih", "2 variabel di 40-55 (4 aturan aktif)", 45, 50, 60, 60),
    _kasus("K14", "tumpang_tindih", "2 variabel di 65-80 (4 aturan aktif)", 70, 75, 90, 90),
    _kasus("K15", "tumpang_tindih", "1 di 40-55 + 1 di 65-80 (4 aturan aktif)", 47.5, 72.5, 60, 60),
    _kasus("K16", "tumpang_tindih", "3 variabel di 40-55 (8 aturan aktif)", 43, 47.5, 52, 60),
    _kasus("K17", "tumpang_tindih", "3 variabel di 65-80 (8 aturan aktif)", 68, 72.5, 77, 90),
    _kasus("K18", "tumpang_tindih", "4 variabel simetris tengah 40-55 (16 aturan)", 47.5, 47.5, 47.5, 47.5),
    _kasus("K19", "tumpang_tindih", "4 variabel condong bawah 40-55 (16 aturan)", 42, 44, 46, 48),
    _kasus("K20", "tumpang_tindih", "4 variabel condong atas 40-55 (16 aturan)", 50, 52, 53, 54),
    _kasus("K21", "tumpang_tindih", "4 variabel simetris tengah 65-80 (16 aturan)", 72.5, 72.5, 72.5, 72.5),
    _kasus("K22", "tumpang_tindih", "4 variabel condong bawah 65-80 (16 aturan)", 67, 69, 71, 73),
    _kasus("K23", "tumpang_tindih", "4 variabel condong atas 65-80 (16 aturan)", 75, 76, 78, 79),
    _kasus("K24", "tumpang_tindih", "2 di 40-55 + 2 di 65-80 (16 aturan)", 45, 50, 70, 75),
    # --- 6 Kasus Batas / Ekstrem (0, 40, 55, 65, 80, 100) ---
    _kasus("K25", "batas", "Batas ekstrem bawah 0", 0, 0, 0, 0),
    _kasus("K26", "batas", "Batas tepat 40 (ujung Kurang / awal Cukup)", 40, 40, 40, 40),
    _kasus("K27", "batas", "Batas tepat 55 (ujung Cukup kiri)", 55, 55, 55, 55),
    _kasus("K28", "batas", "Batas tepat 65 (ujung Cukup kanan / awal Baik)", 65, 65, 65, 65),
    _kasus("K29", "batas", "Batas tepat 80 (awal penuh Baik)", 80, 80, 80, 80),
    _kasus("K30", "batas", "Batas ekstrem atas 100", 100, 100, 100, 100),
)


def _trapmf_scalar(x: float, a: float, b: float, c: float, d: float) -> float:
    left = (1.0 if x >= a else 0.0) if b <= a else min(1.0, max(0.0, (x - a) / (b - a)))
    right = (1.0 if x <= d else 0.0) if d <= c else min(1.0, max(0.0, (d - x) / (d - c)))
    return min(left, right)


def _konsekuen(combo: tuple[str, ...]) -> str:
    rata = sum(_LEVEL[lbl] for lbl in combo) / len(combo)
    if rata <= 1.5:
        return "Kurang"
    if rata < 2.5:
        return "Cukup"
    return "Baik"


def _integrasi_segmen_datar(x_min: float, x_max: float, tinggi: float) -> tuple[float, float]:
    """Luas dan momen pertama segmen konstan pada [x_min, x_max]."""
    luas = tinggi * (x_max - x_min)
    momen = tinggi * (x_max**2 - x_min**2) / 2.0
    return luas, momen


def _integrasi_segmen_transisi(
    x_min: float, x_max: float, w_kiri: float, w_kanan: float
) -> tuple[float, float]:
    """Luas dan momen pertama segmen transisi linear sepotong-sepotong pada [x_min, x_max]."""
    lebar = x_max - x_min
    titik = sorted(
        {
            x_min,
            x_max,
            (x_min + x_max) / 2.0,
            x_max - lebar * w_kiri,
            x_min + lebar * w_kanan,
            x_max - lebar * w_kanan,
            x_min + lebar * w_kiri,
        }
    )

    def nilai_agg(x: float) -> float:
        mu_kiri = min(w_kiri, (x_max - x) / lebar)
        mu_kanan = min(w_kanan, (x - x_min) / lebar)
        return max(mu_kiri, mu_kanan)

    luas = 0.0
    momen = 0.0
    for a, b in zip(titik, titik[1:]):
        if b - a <= 1e-12:
            continue
        ya = nilai_agg(a)
        yb = nilai_agg(b)
        luas += ((ya + yb) / 2.0) * (b - a)
        momen += ((b - a) / 6.0) * (ya * (2.0 * a + b) + yb * (a + 2.0 * b))
    return luas, momen


@dataclass(frozen=True)
class HasilKontinu:
    kekuatan_output: dict[str, float]
    aturan_aktif_count: int
    total_luas: float
    total_momen: float
    centroid: float
    derajat: dict[str, float]
    label: str
    klaster: int


def hitung_fuzzy_kontinu(skor: dict[str, float]) -> HasilKontinu:
    """Hitung inferensi Mamdani EDOM menggunakan integral kontinu analitik 5 segmen."""
    fuzz = {
        var: {lbl: _trapmf_scalar(float(skor[var]), *HIMPUNAN[lbl]) for lbl in LABELS}
        for var in KOMPETENSI
    }

    strength = {lbl: 0.0 for lbl in LABELS}
    aturan_aktif_count = 0
    for combo in product(LABELS, repeat=len(KOMPETENSI)):
        w = min(fuzz[var][lbl] for var, lbl in zip(KOMPETENSI, combo))
        if w > 0.0:
            aturan_aktif_count += 1
            kons = _konsekuen(combo)
            if w > strength[kons]:
                strength[kons] = w

    segmen = [
        _integrasi_segmen_datar(0.0, 40.0, strength["Kurang"]),
        _integrasi_segmen_transisi(40.0, 55.0, strength["Kurang"], strength["Cukup"]),
        _integrasi_segmen_datar(55.0, 65.0, strength["Cukup"]),
        _integrasi_segmen_transisi(65.0, 80.0, strength["Cukup"], strength["Baik"]),
        _integrasi_segmen_datar(80.0, 100.0, strength["Baik"]),
    ]
    total_luas = sum(a for a, _ in segmen)
    total_momen = sum(m for _, m in segmen)
    centroid = total_momen / total_luas if total_luas > 0.0 else 50.0

    derajat = {lbl: _trapmf_scalar(centroid, *HIMPUNAN[lbl]) for lbl in LABELS}
    label = max(derajat, key=lambda k: derajat[k])
    return HasilKontinu(
        kekuatan_output=strength,
        aturan_aktif_count=aturan_aktif_count,
        total_luas=total_luas,
        total_momen=total_momen,
        centroid=centroid,
        derajat=derajat,
        label=label,
        klaster=KLASTER_KODE[label],
    )


def ringkasan_metrik(selisih: list[float]) -> dict[str, float]:
    """Hitung MAE, RMSE, dan selisih maksimum dari daftar selisih absolut."""
    n = len(selisih)
    return {
        "mae": sum(selisih) / n,
        "rmse": sqrt(sum(d * d for d in selisih) / n),
        "max_diff": max(selisih),
    }
