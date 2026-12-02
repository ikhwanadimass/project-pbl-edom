"""Mesin inferensi fuzzy Mamdani generik (numpy saja, tanpa scikit-fuzzy).

Tahapan:
  1. Fuzzifikasi   : nilai tegas -> derajat keanggotaan tiap himpunan
  2. Evaluasi aturan: operator AND = min
  3. Implikasi     : min (memotong himpunan output setinggi kekuatan aturan)
  4. Agregasi      : max antar semua aturan
  5. Defuzzifikasi : centroid (titik berat) pada universe diskret
"""
from dataclasses import dataclass

import numpy as np


def trapmf(x, a, b, c, d):
    """Fungsi keanggotaan trapesium. Segitiga = trapesium dengan b == c.

    Bahu kiri (a == b) dan bahu kanan (c == d) bernilai 1 tepat di titiknya.
    """
    x = np.asarray(x, dtype=float)
    left = np.where(x >= a, 1.0, 0.0) if b <= a else np.clip((x - a) / (b - a), 0.0, 1.0)
    right = np.where(x <= d, 1.0, 0.0) if d <= c else np.clip((d - x) / (d - c), 0.0, 1.0)
    return np.minimum(left, right)


@dataclass(frozen=True)
class FuzzySet:
    label: str
    params: tuple[float, float, float, float]

    def mu(self, x):
        return trapmf(x, *self.params)


@dataclass(frozen=True)
class Rule:
    id: int
    antecedent: tuple[tuple[str, str], ...]  # ((variabel, label), ...) digabung dengan AND
    consequent: str

    def as_dict(self) -> dict:
        return {"id": self.id, "jika": dict(self.antecedent), "maka": self.consequent}


@dataclass
class InferenceResult:
    crisp: float
    label: str
    derajat_output: dict[str, float]
    kekuatan_output: dict[str, float]
    fuzzifikasi: dict[str, dict[str, float]]
    aturan_aktif: list[tuple[Rule, float]]


class MamdaniEngine:
    def __init__(
        self,
        input_sets: dict[str, list[FuzzySet]],
        output_sets: list[FuzzySet],
        rules: list[Rule],
        universe: np.ndarray,
    ):
        self.input_sets = input_sets
        self.output_sets = output_sets  # urut dari rendah ke tinggi
        self.rules = rules
        self.universe = universe
        self._out_mu = {s.label: s.mu(universe) for s in output_sets}
        self._validate()

    def _validate(self) -> None:
        out_labels = {s.label for s in self.output_sets}
        for r in self.rules:
            for var, lbl in r.antecedent:
                if var not in self.input_sets or lbl not in {s.label for s in self.input_sets[var]}:
                    raise ValueError(f"Aturan {r.id}: {var}={lbl} tidak dikenal")
            if r.consequent not in out_labels:
                raise ValueError(f"Aturan {r.id}: konsekuen {r.consequent} tidak dikenal")

    def fuzzify(self, var: str, x: float) -> dict[str, float]:
        sets = self.input_sets[var]
        lo = min(s.params[0] for s in sets)
        hi = max(s.params[3] for s in sets)
        if not (lo - 1e-9 <= x <= hi + 1e-9):  # juga menolak NaN
            raise ValueError(f"Nilai {var}={x} di luar rentang [{lo}, {hi}]")
        return {s.label: float(s.mu(x)) for s in sets}

    def infer(self, inputs: dict[str, float]) -> InferenceResult:
        if set(inputs) != set(self.input_sets):
            raise ValueError(f"Input harus tepat: {sorted(self.input_sets)}")
        fuzz = {v: self.fuzzify(v, float(inputs[v])) for v in self.input_sets}

        strength = {s.label: 0.0 for s in self.output_sets}
        fired: list[tuple[Rule, float]] = []
        for r in self.rules:
            w = min(fuzz[v][l] for v, l in r.antecedent)
            if w > 0:
                fired.append((r, w))
                strength[r.consequent] = max(strength[r.consequent], w)

        # Agregasi max dari himpunan output yang sudah dipotong (implikasi min).
        # Hasilnya sama dengan agregasi per-aturan karena aturan berkonsekuen sama
        # memakai himpunan yang sama.
        agg = np.zeros_like(self.universe)
        for lbl, w in strength.items():
            if w > 0:
                agg = np.maximum(agg, np.minimum(w, self._out_mu[lbl]))

        area = float(agg.sum())
        crisp = float((self.universe * agg).sum() / area) if area > 0 else float(self.universe.mean())

        derajat = {s.label: float(s.mu(crisp)) for s in self.output_sets}
        # max() mengambil yang pertama bila seri -> label yang lebih rendah (konservatif)
        label = max(derajat, key=lambda k: derajat[k])
        return InferenceResult(crisp, label, derajat, strength, fuzz, fired)
