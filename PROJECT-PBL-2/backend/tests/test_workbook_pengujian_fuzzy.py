"""Pengujian generator dan evaluasi rumus live workbook `pengujian_fuzzy.xlsx`."""
from pathlib import Path
import re
import shutil
import subprocess
import sys

import openpyxl
from openpyxl.utils import get_column_letter
import pytest

from app.fuzzy.edom_config import HIMPUNAN, KOMPETENSI, LABELS, hitung_fuzzy
from scripts.generate_pengujian_fuzzy import buat_workbook_pengujian
from tests.fuzzy_verifikasi_ref import (
    DATASET_30_KASUS,
    _trapmf_scalar,
    hitung_fuzzy_kontinu,
    ringkasan_metrik,
)

REPO_ROOT = Path(__file__).resolve().parents[3]
DOCS_WORKBOOK_PATH = REPO_ROOT / "docs" / "pengujian_fuzzy.xlsx"

FORBIDDEN_FORMULA_FUNCS = re.compile(r"\b(LET|LAMBDA|XLOOKUP|MAXIFS|MINIFS)\s*\(", re.IGNORECASE)
ALLOWED_YELLOW_RGB = {"00FFD966", "FFFFD966", "00FFF200", "FFFFF200", "00FFFF00", "FFFFFF00"}
EXCEL_ERROR_PREFIXES = ("#NULL!", "#DIV/0!", "#VALUE!", "#REF!", "#NAME?", "#NUM!", "#N/A", "#CALC!")


def _collect_formulas(ws) -> list[tuple[str, str]]:
    formulas = []
    for row in ws.iter_rows(values_only=False):
        for cell in row:
            if isinstance(cell.value, str) and cell.value.startswith("="):
                formulas.append((cell.coordinate, cell.value))
    return formulas


def _assert_struktur_rumus_dan_gaya_valid(xlsx_path: Path) -> None:
    """Audit struktur 3 sheet, 30 kasus, 81 aturan, rumus standar, dan gaya minimal."""
    assert xlsx_path.exists(), f"Workbook tidak ditemukan: {xlsx_path}"

    wb = openpyxl.load_workbook(xlsx_path, data_only=False)
    assert wb.sheetnames == ["Basis 81 Aturan", "Perhitungan Detail", "Ringkasan Perbandingan"]

    for name in wb.sheetnames:
        assert "pakar" not in name.lower()
        assert "ground" not in name.lower()

    ws_rules = wb["Basis 81 Aturan"]
    rule_ids = [
        ws_rules.cell(row=r, column=1).value
        for r in range(1, ws_rules.max_row + 1)
        if isinstance(ws_rules.cell(row=r, column=1).value, int)
    ]
    assert rule_ids == list(range(1, 82))

    ws_det = wb["Perhitungan Detail"]
    detail_codes = [ws_det.cell(row=5, column=4 + idx).value for idx in range(len(DATASET_30_KASUS))]
    assert detail_codes == [k.kode for k in DATASET_30_KASUS]

    total_formulas = 0
    for name in wb.sheetnames:
        ws = wb[name]
        formulas = _collect_formulas(ws)
        total_formulas += len(formulas)
        for coord, formula in formulas:
            assert not FORBIDDEN_FORMULA_FUNCS.search(formula), (
                f"Fungsi non-kompatibel di {name}!{coord}: {formula}"
            )
    assert total_formulas > 3000

    ws_ring = wb["Ringkasan Perbandingan"]
    row_nums = [
        ws_ring.cell(row=r, column=1).value
        for r in range(1, ws_ring.max_row + 1)
        if isinstance(ws_ring.cell(row=r, column=1).value, int)
    ]
    assert row_nums == list(range(1, 31))

    for name in wb.sheetnames:
        ws = wb[name]
        for row in ws.iter_rows(values_only=False):
            for cell in row:
                if cell.font and cell.font.color and cell.font.color.type == "rgb":
                    assert cell.font.color.rgb in ("00000000", "FF000000"), (
                        f"Warna teks tidak bawaan di {name}!{cell.coordinate}: {cell.font.color.rgb}"
                    )
                if cell.fill and cell.fill.fill_type == "solid":
                    assert cell.fill.fgColor.rgb in ALLOWED_YELLOW_RGB, (
                        f"Warna latar selain kuning di {name}!{cell.coordinate}: {cell.fill.fgColor.rgb}"
                    )


def test_workbook_memuat_30_kasus_81_aturan_rumus_standar_dan_gaya_minimal(tmp_path: Path):
    out_path = tmp_path / "pengujian_fuzzy.xlsx"
    result_path = buat_workbook_pengujian(out_path, DATASET_30_KASUS)

    assert result_path == out_path
    _assert_struktur_rumus_dan_gaya_valid(out_path)


def test_workbook_repositori_memuat_30_kasus_terkini_tanpa_lock_file():
    lock_path = DOCS_WORKBOOK_PATH.with_name(f"~${DOCS_WORKBOOK_PATH.name}")
    assert not lock_path.exists(), f"Lock file sementara Excel masih ada: {lock_path}"
    _assert_struktur_rumus_dan_gaya_valid(DOCS_WORKBOOK_PATH)


def _evaluasi_dengan_excel_com(source_xlsx: Path, evaluated_xlsx: Path) -> None:
    """Buka salinan workbook via Microsoft Excel COM, hitung ulang seluruh rumus, lalu simpan."""
    if sys.platform != "win32":
        pytest.skip("Evaluasi Excel COM hanya tersedia di Windows")

    shutil.copy2(source_xlsx, evaluated_xlsx)
    src_str = str(evaluated_xlsx.resolve()).replace("'", "''")
    ps_script = f"""
$ErrorActionPreference = 'Stop'
$xl = $null
$wb = $null
try {{
    try {{
        $xl = New-Object -ComObject Excel.Application
    }} catch {{
        exit 2
    }}
    $xl.Visible = $false
    $xl.DisplayAlerts = $false
    $wb = $xl.Workbooks.Open('{src_str}')
    $xl.CalculateFullRebuild()
    $wb.Save()
}} finally {{
    if ($wb -ne $null) {{
        $wb.Close($false)
        [System.Runtime.Interopservices.Marshal]::ReleaseComObject($wb) | Out-Null
    }}
    if ($xl -ne $null) {{
        $xl.Quit()
        [System.Runtime.Interopservices.Marshal]::ReleaseComObject($xl) | Out-Null
    }}
}}
"""
    proc = subprocess.run(
        ["powershell", "-NoProfile", "-Command", ps_script],
        capture_output=True,
        text=True,
        timeout=60,
    )
    if proc.returncode == 2:
        pytest.skip("Microsoft Excel COM tidak terpasang di lingkungan ini")
    if proc.returncode != 0:
        pytest.fail(f"Evaluasi Excel COM gagal: {proc.stderr or proc.stdout}")


def _find_row_by_col_b(ws, text: str) -> int:
    for r in range(1, ws.max_row + 1):
        if ws.cell(row=r, column=2).value == text:
            return r
    raise AssertionError(f"Baris '{text}' tidak ditemukan di sheet {ws.title}")


def test_evaluasi_excel_live_cocok_dengan_integral_kontinu_dan_aplikasi(tmp_path: Path):
    assert DOCS_WORKBOOK_PATH.exists(), f"Workbook belum dibuat di {DOCS_WORKBOOK_PATH}"

    evaluated_path = tmp_path / "pengujian_fuzzy_evaluated.xlsx"
    _evaluasi_dengan_excel_com(DOCS_WORKBOOK_PATH, evaluated_path)

    wb = openpyxl.load_workbook(evaluated_path, data_only=True)

    for name in wb.sheetnames:
        ws = wb[name]
        for row in ws.iter_rows(values_only=False):
            for cell in row:
                val = cell.value
                if isinstance(val, str) and val.startswith(EXCEL_ERROR_PREFIXES):
                    pytest.fail(f"Error rumus Excel di {name}!{cell.coordinate}: {val}")

    ws_rules = wb["Basis 81 Aturan"]
    assert ws_rules["C11"].value == 15
    assert ws_rules["C12"].value == 51
    assert ws_rules["C13"].value == 15
    assert ws_rules["C14"].value == 81

    ws_det = wb["Perhitungan Detail"]
    row_aktif = _find_row_by_col_b(ws_det, "Jumlah Aturan Aktif (Kekuatan > 0)")
    row_w_k = _find_row_by_col_b(ws_det, "Kekuatan Output Kurang")
    row_w_c = _find_row_by_col_b(ws_det, "Kekuatan Output Cukup")
    row_w_b = _find_row_by_col_b(ws_det, "Kekuatan Output Baik")
    row_luas = _find_row_by_col_b(ws_det, "Total Luas Agregat")
    row_momen = _find_row_by_col_b(ws_det, "Total Momen Pertama")
    row_centroid = _find_row_by_col_b(ws_det, "Centroid Kontinu (Excel)")
    row_label = _find_row_by_col_b(ws_det, "Label Klaster Kinerja (Excel)")
    row_kode = _find_row_by_col_b(ws_det, "Kode Klaster (Excel)")

    ws_ring = wb["Ringkasan Perbandingan"]
    referensi = [(kasus, hitung_fuzzy_kontinu(kasus.skor), hitung_fuzzy(kasus.skor)) for kasus in DATASET_30_KASUS]

    selisih_list: list[float] = []
    for idx, (kasus, kont, app_res) in enumerate(referensi):
        col = 4 + idx
        col_letter = get_column_letter(col)
        assert ws_det[f"{col_letter}5"].value == kasus.kode

        r_fuzz = 14
        for var in KOMPETENSI:
            for lbl in LABELS:
                expected_mu = _trapmf_scalar(kasus.skor[var], *HIMPUNAN[lbl])
                assert ws_det.cell(row=r_fuzz, column=col).value == pytest.approx(expected_mu, abs=1e-9)
                r_fuzz += 1

        assert ws_det.cell(row=row_aktif, column=col).value == kont.aturan_aktif_count
        assert ws_det.cell(row=row_w_k, column=col).value == pytest.approx(kont.kekuatan_output["Kurang"], abs=1e-9)
        assert ws_det.cell(row=row_w_c, column=col).value == pytest.approx(kont.kekuatan_output["Cukup"], abs=1e-9)
        assert ws_det.cell(row=row_w_b, column=col).value == pytest.approx(kont.kekuatan_output["Baik"], abs=1e-9)
        assert ws_det.cell(row=row_luas, column=col).value == pytest.approx(kont.total_luas, abs=1e-9)
        assert ws_det.cell(row=row_momen, column=col).value == pytest.approx(kont.total_momen, abs=1e-9)
        assert ws_det.cell(row=row_centroid, column=col).value == pytest.approx(kont.centroid, abs=1e-9)
        assert ws_det.cell(row=row_label, column=col).value == kont.label
        assert ws_det.cell(row=row_kode, column=col).value == kont.klaster

        selisih_abs = abs(kont.centroid - app_res["skor_fuzzy"])
        selisih_list.append(selisih_abs)

        r = 8 + idx
        assert ws_ring.cell(row=r, column=1).value == idx + 1
        assert ws_ring.cell(row=r, column=2).value == kasus.kode
        assert ws_ring.cell(row=r, column=3).value == kasus.kategori
        assert ws_ring.cell(row=r, column=10).value == pytest.approx(kont.centroid, abs=1e-9)
        assert ws_ring.cell(row=r, column=11).value == kont.label
        assert ws_ring.cell(row=r, column=12).value == kont.klaster
        assert ws_ring.cell(row=r, column=13).value == pytest.approx(app_res["skor_fuzzy"], abs=1e-9)
        assert ws_ring.cell(row=r, column=16).value == pytest.approx(selisih_abs, abs=1e-9)
        assert ws_ring.cell(row=r, column=18).value == "COCOK"
        assert ws_ring.cell(row=r, column=19).value == "COCOK"

    metrik = ringkasan_metrik(selisih_list)
    assert ws_ring["A5"].value == 30
    assert ws_ring["B5"].value == pytest.approx(1.0, abs=1e-9)
    assert ws_ring["C5"].value == pytest.approx(1.0, abs=1e-9)
    assert ws_ring["D5"].value == pytest.approx(metrik["mae"], abs=1e-9)
    assert ws_ring["E5"].value == pytest.approx(metrik["rmse"], abs=1e-9)
    assert ws_ring["F5"].value == pytest.approx(metrik["max_diff"], abs=1e-9)
