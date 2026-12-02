"""Konfigurasi fuzzy khusus EDOM: himpunan, aturan, dan pemetaan klaster.

Semua yang perlu disesuaikan dosen/tugas (bentuk himpunan, ambang aturan,
kode klaster) ada di file ini.
"""
from functools import lru_cache
from itertools import product
from typing import Any

import numpy as np

from .mamdani import FuzzySet, MamdaniEngine, Rule

# Variabel input = rata-rata Skor Kompetensi (skala 0-100)
KOMPETENSI = ("pedagogik", "profesional", "kepribadian", "sosial")

LABELS = ("Kurang", "Cukup", "Baik")  # urut rendah -> tinggi
KLASTER_KODE = {"Kurang": 1, "Cukup": 3, "Baik": 4}

# Himpunan trapesium (a, b, c, d) di universe 0..100 (selaras fmean(1..5) * 20 -> 20..100).
HIMPUNAN = {
    "Kurang": (0.0, 0.0, 40.0, 55.0),
    "Cukup": (40.0, 55.0, 65.0, 80.0),
    "Baik": (65.0, 80.0, 100.0, 100.0),
}

UNIVERSE_MIN, UNIVERSE_MAX, UNIVERSE_POINTS = 0.0, 100.0, 201

_LEVEL = {"Kurang": 1, "Cukup": 2, "Baik": 3}


def konsekuen(labels: tuple[str, ...]) -> str:
    """Konsekuen aturan dari rata-rata level antecedent (Kurang=1, Cukup=2, Baik=3).

    rata <= 1.5 -> Kurang ; 1.5 < rata < 2.5 -> Cukup ; rata >= 2.5 -> Baik
    Dengan 4 kompetensi bobot sama, ini menghasilkan aturan yang monoton:
    perbaikan satu kompetensi tidak pernah menurunkan hasil.
    """
    rata = sum(_LEVEL[l] for l in labels) / len(labels)
    if rata <= 1.5:
        return "Kurang"
    if rata < 2.5:
        return "Cukup"
    return "Baik"


def buat_aturan(variabel: tuple[str, ...] = KOMPETENSI) -> list[Rule]:
    """Bangkitkan basis aturan lengkap: 3^4 = 81 aturan."""
    return [
        Rule(i, tuple(zip(variabel, combo)), konsekuen(combo))
        for i, combo in enumerate(product(LABELS, repeat=len(variabel)), start=1)
    ]


@lru_cache(maxsize=1)
def get_engine() -> MamdaniEngine:
    sets = [FuzzySet(l, HIMPUNAN[l]) for l in LABELS]
    return MamdaniEngine(
        input_sets={v: sets for v in KOMPETENSI},
        output_sets=sets,
        rules=buat_aturan(),
        universe=np.linspace(UNIVERSE_MIN, UNIVERSE_MAX, UNIVERSE_POINTS),
    )


def hitung_fuzzy(skor: dict[str, float], detail: bool = False) -> dict[str, Any]:
    """skor: {'pedagogik': 85.0, 'profesional': 78.0, 'kepribadian': 90.0, 'sosial': 82.0}"""
    res = get_engine().infer(skor)
    out: dict[str, Any] = {
        "skor_fuzzy": round(res.crisp, 3),
        "klaster": KLASTER_KODE[res.label],
        "label": res.label,
        "derajat": {l: round(d, 3) for l, d in res.derajat_output.items()},
    }
    if detail:
        out["fuzzifikasi"] = {
            v: {l: round(d, 3) for l, d in degs.items()} for v, degs in res.fuzzifikasi.items()
        }
        out["kekuatan_output"] = {l: round(w, 3) for l, w in res.kekuatan_output.items()}
        out["aturan_aktif"] = [
            {**r.as_dict(), "kekuatan": round(w, 3)}
            for r, w in sorted(res.aturan_aktif, key=lambda t: -t[1])
        ]
    return out
