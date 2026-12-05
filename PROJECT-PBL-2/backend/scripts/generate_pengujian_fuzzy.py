"""Generator deterministik workbook verifikasi Mamdani `pengujian_fuzzy.xlsx`.

Menghasilkan workbook 3 sheet (Basis 81 Aturan, Perhitungan Detail, Ringkasan Perbandingan)
dengan rumus Excel standar (tanpa makro/VBA dan tanpa LET/LAMBDA) serta integral kontinu
analitik 5 segmen.
"""
from __future__ import annotations

import argparse
from dataclasses import dataclass
from pathlib import Path
from typing import TYPE_CHECKING, Callable, Sequence

import openpyxl
from openpyxl.styles import Alignment, Border, Font, PatternFill, Side
from openpyxl.utils import get_column_letter

from app.fuzzy.edom_config import HIMPUNAN, KLASTER_KODE, KOMPETENSI, LABELS, buat_aturan, hitung_fuzzy

if TYPE_CHECKING:
    from tests.fuzzy_verifikasi_ref import KasusUji

KASUS_WAKIL_KODE: tuple[str, ...] = ("K06", "K15", "K26")

# Gaya visual sederhana: teks hitam bawaan, latar kuning kontras hanya di header & ringkasan.
FONT_REGULAR = Font(name="Calibri", size=11, bold=False)
FONT_BOLD = Font(name="Calibri", size=11, bold=True)
FONT_TITLE = Font(name="Calibri", size=13, bold=True)
FILL_YELLOW = PatternFill(fill_type="solid", fgColor="FFD966")
FILL_NONE = PatternFill(fill_type=None)

_THIN = Side(style="thin", color="BFBFBF")
BORDER_CELL = Border(left=_THIN, right=_THIN, top=_THIN, bottom=_THIN)

PARAM_ROW_BY_LABEL = {"Kurang": 5, "Cukup": 6, "Baik": 7}
RULE_START_ROW_BASIS = 17
DETAIL_FUZZ_START_ROW = 14
DETAIL_RULE_START_ROW = 29


@dataclass(frozen=True)
class DetailRowMap:
    """Koordinat baris ringkasan pada sheet `Perhitungan Detail` untuk dirujuk sheet lain."""

    row_aturan_aktif: int
    row_centroid: int
    row_label: int
    row_klaster: int


def _style_cell(
    cell,
    *,
    bold: bool = False,
    title: bool = False,
    yellow: bool = False,
    num_format: str | None = None,
    align: str | None = None,
    border: bool = True,
) -> None:
    cell.font = FONT_TITLE if title else (FONT_BOLD if bold else FONT_REGULAR)
    cell.fill = FILL_YELLOW if yellow else FILL_NONE
    if border:
        cell.border = BORDER_CELL
    if num_format:
        cell.number_format = num_format
    if align:
        cell.alignment = Alignment(horizontal=align, vertical="center")


def _style_range(ws, min_col: int, min_row: int, max_col: int, max_row: int, **kwargs) -> None:
    for r in range(min_row, max_row + 1):
        for c in range(min_col, max_col + 1):
            _style_cell(ws.cell(row=r, column=c), **kwargs)


def _trapmf_formula(x_ref: str, param_row: int) -> str:
    """Rumus trapesium standar (a, b, c, d) dari sheet 'Basis 81 Aturan' tanpa #DIV/0!."""
    s = "'Basis 81 Aturan'"
    a = f"{s}!$B${param_row}"
    b = f"{s}!$C${param_row}"
    c = f"{s}!$D${param_row}"
    d = f"{s}!$E${param_row}"
    left = f"IF({b}<={a},IF({x_ref}>={a},1,0),MAX(0,MIN(1,({x_ref}-{a})/({b}-{a}))))"
    right = f"IF({d}<={c},IF({x_ref}<={d},1,0),MAX(0,MIN(1,({d}-{x_ref})/({d}-{c}))))"
    return f"=MIN({left},{right})"


def _group_contiguous_ranges(col_letter: str, rows: list[int]) -> str:
    """Gabungkan nomor baris berurutan menjadi argumen rentang Excel yang ringkas untuk MAX."""
    if not rows:
        return "0"
    ranges: list[str] = []
    start = prev = rows[0]
    for r in rows[1:]:
        if r == prev + 1:
            prev = r
        else:
            ranges.append(f"{col_letter}{start}" if start == prev else f"{col_letter}{start}:{col_letter}{prev}")
            start = prev = r
    ranges.append(f"{col_letter}{start}" if start == prev else f"{col_letter}{start}:{col_letter}{prev}")
    return ",".join(ranges)


def _bangun_sheet_basis_aturan(wb: openpyxl.Workbook, rules) -> None:
    ws = wb.active
    ws.title = "Basis 81 Aturan"

    ws["A1"] = "Basis 81 Aturan & Parameter Himpunan Fuzzy Mamdani EDOM"
    _style_range(ws, 1, 1, 12, 1, title=True, yellow=True, border=False)

    ws["A3"] = "Parameter Himpunan Trapesium (Domain 0 - 100)"
    _style_range(ws, 1, 3, 7, 3, bold=True, yellow=True)

    param_headers = ["Term", "a", "b", "c", "d", "Level Antecedent", "Kode Klaster"]
    for idx, h in enumerate(param_headers, start=1):
        _style_cell(ws.cell(row=4, column=idx, value=h), bold=True, yellow=True, align="center")

    level_map = {lbl: idx for idx, lbl in enumerate(LABELS, start=1)}
    for lbl in LABELS:
        r = PARAM_ROW_BY_LABEL[lbl]
        a, b, c, d = HIMPUNAN[lbl]
        vals = [lbl, a, b, c, d, level_map[lbl], KLASTER_KODE[lbl]]
        for idx, val in enumerate(vals, start=1):
            _style_cell(
                ws.cell(row=r, column=idx, value=val),
                align="center" if idx > 1 else "left",
                num_format="0.0" if 2 <= idx <= 5 else "0",
            )

    ws["A9"] = "Ringkasan Distribusi 81 Aturan"
    _style_range(ws, 1, 9, 4, 9, bold=True, yellow=True)
    for idx, h in enumerate(["Konsekuen", "Aturan Rata-rata Level", "Jumlah Aturan", "Kode Klaster"], start=1):
        _style_cell(ws.cell(row=10, column=idx, value=h), bold=True, yellow=True, align="center")

    dist_rows = [
        ("Kurang", "rata <= 1.5", 5),
        ("Cukup", "1.5 < rata < 2.5", 6),
        ("Baik", "rata >= 2.5", 7),
    ]
    for offset, (lbl, cond_desc, param_row) in enumerate(dist_rows):
        r = 11 + offset
        _style_cell(ws.cell(row=r, column=1, value=lbl))
        _style_cell(ws.cell(row=r, column=2, value=cond_desc))
        _style_cell(ws.cell(row=r, column=3, value=f"=COUNTIF($K$17:$K$97,A{r})"), num_format="0", align="center")
        _style_cell(ws.cell(row=r, column=4, value=f"=G{param_row}"), num_format="0", align="center")

    _style_cell(ws.cell(row=14, column=1, value="Total"), bold=True, yellow=True)
    _style_cell(ws.cell(row=14, column=2, value="Semua kombinasi (3^4)"), bold=True, yellow=True)
    _style_cell(ws.cell(row=14, column=3, value="=SUM(C11:C13)"), bold=True, yellow=True, num_format="0", align="center")
    _style_cell(ws.cell(row=14, column=4, value="-"), bold=True, yellow=True, align="center")

    rule_headers = [
        "ID",
        "Pedagogik",
        "Profesional",
        "Kepribadian",
        "Sosial",
        "Lvl Ped",
        "Lvl Pro",
        "Lvl Kep",
        "Lvl Sos",
        "Rata-rata Level",
        "Konsekuen Klaster Kinerja",
        "Kode Klaster",
    ]
    for idx, h in enumerate(rule_headers, start=1):
        _style_cell(ws.cell(row=16, column=idx, value=h), bold=True, yellow=True, align="center")

    for i, rule in enumerate(rules):
        r = RULE_START_ROW_BASIS + i
        _style_cell(ws.cell(row=r, column=1, value=rule.id), num_format="0", align="center")
        for j, (_, lbl) in enumerate(rule.antecedent):
            ant_col = 2 + j
            lvl_col = 6 + j
            ant_letter = get_column_letter(ant_col)
            _style_cell(ws.cell(row=r, column=ant_col, value=lbl), align="center")
            _style_cell(
                ws.cell(
                    row=r,
                    column=lvl_col,
                    value=f'=IF({ant_letter}{r}="Kurang",$F$5,IF({ant_letter}{r}="Cukup",$F$6,$F$7))',
                ),
                num_format="0",
                align="center",
            )
        _style_cell(ws.cell(row=r, column=10, value=f"=AVERAGE(F{r}:I{r})"), num_format="0.00", align="center")
        _style_cell(
            ws.cell(row=r, column=11, value=f'=IF(J{r}<=1.5,"Kurang",IF(J{r}<2.5,"Cukup","Baik"))'),
            align="center",
        )
        _style_cell(
            ws.cell(row=r, column=12, value=f'=IF(K{r}="Kurang",$G$5,IF(K{r}="Cukup",$G$6,$G$7))'),
            num_format="0",
            align="center",
        )

    widths = {1: 8, 2: 14, 3: 14, 4: 14, 5: 14, 6: 16, 7: 14, 8: 10, 9: 10, 10: 16, 11: 26, 12: 14}
    for col_idx, width in widths.items():
        ws.column_dimensions[get_column_letter(col_idx)].width = width
    ws.freeze_panes = "A17"


def _bangun_segmen_datar(
    ws,
    *,
    start_row: int,
    seg_label: str,
    desc: str,
    x_min: int,
    x_max: int,
    strength_row: int,
    n_cases: int,
) -> tuple[int, int]:
    """Tulis rumus luas dan momen untuk segmen datar [x_min, x_max]."""
    luas_row = start_row
    momen_row = start_row + 1
    _style_cell(ws.cell(row=luas_row, column=1, value=seg_label), align="center")
    _style_cell(ws.cell(row=luas_row, column=2, value=f"Luas {seg_label} [{x_min}, {x_max}]"))
    _style_cell(ws.cell(row=luas_row, column=3, value=desc))
    _style_cell(ws.cell(row=momen_row, column=1, value=seg_label), align="center")
    _style_cell(ws.cell(row=momen_row, column=2, value=f"Momen {seg_label} [{x_min}, {x_max}]"))
    _style_cell(ws.cell(row=momen_row, column=3, value=desc))
    for idx in range(n_cases):
        col = get_column_letter(4 + idx)
        _style_cell(ws.cell(row=luas_row, column=4 + idx, value=f"={col}{strength_row}*({x_max}-{x_min})"), num_format="0.0000")
        _style_cell(
            ws.cell(row=momen_row, column=4 + idx, value=f"={col}{strength_row}*({x_max}^2-{x_min}^2)/2"),
            num_format="0.0000",
        )
    return luas_row, momen_row


def _bangun_segmen_transisi(
    ws,
    *,
    start_row: int,
    seg_label: str,
    desc: str,
    x_min: int,
    x_max: int,
    w_left_row: int,
    w_right_row: int,
    n_cases: int,
) -> tuple[int, int]:
    """Tulis rumus pemecahan titik potong (SMALL) dan integral linear sepotong-sepotong."""
    lebar = x_max - x_min
    p_start = start_row
    p_defs = [
        ("p1 (x_min)", f"={x_min}"),
        ("p2 (x_max)", f"={x_max}"),
        ("p3 (titik tengah)", f"=({x_min}+{x_max})/2"),
        ("p4 (potong w_kiri turun)", f"={x_max}-{lebar}*{{col}}{w_left_row}"),
        ("p5 (potong w_kanan naik)", f"={x_min}+{lebar}*{{col}}{w_right_row}"),
        ("p6 (potong w_kanan turun)", f"={x_max}-{lebar}*{{col}}{w_right_row}"),
        ("p7 (potong w_kiri naik)", f"={x_min}+{lebar}*{{col}}{w_left_row}"),
    ]
    for k, (lbl, tmpl) in enumerate(p_defs):
        r = p_start + k
        _style_cell(ws.cell(row=r, column=1, value=seg_label), align="center")
        _style_cell(ws.cell(row=r, column=2, value=f"Titik Kandidat {lbl}"))
        _style_cell(ws.cell(row=r, column=3, value=desc))
        for idx in range(n_cases):
            col = get_column_letter(4 + idx)
            _style_cell(ws.cell(row=r, column=4 + idx, value=tmpl.format(col=col)), num_format="0.0000")

    t_start = p_start + 7
    for k in range(1, 8):
        r = t_start + k - 1
        _style_cell(ws.cell(row=r, column=1, value=seg_label), align="center")
        _style_cell(ws.cell(row=r, column=2, value=f"Titik Terurut t{k} (SMALL)"))
        _style_cell(ws.cell(row=r, column=3, value=desc))
        for idx in range(n_cases):
            col = get_column_letter(4 + idx)
            _style_cell(
                ws.cell(row=r, column=4 + idx, value=f"=SMALL({col}${p_start}:{col}${p_start+6},{k})"),
                num_format="0.0000",
            )

    y_start = t_start + 7
    for k in range(1, 8):
        r = y_start + k - 1
        t_row = t_start + k - 1
        _style_cell(ws.cell(row=r, column=1, value=seg_label), align="center")
        _style_cell(ws.cell(row=r, column=2, value=f"Nilai Agregasi y(t{k})"))
        _style_cell(ws.cell(row=r, column=3, value=desc))
        for idx in range(n_cases):
            col = get_column_letter(4 + idx)
            formula = (
                f"=MAX(MIN({col}${w_left_row},({x_max}-{col}{t_row})/{lebar}),"
                f"MIN({col}${w_right_row},({col}{t_row}-{x_min})/{lebar}))"
            )
            _style_cell(ws.cell(row=r, column=4 + idx, value=formula), num_format="0.0000")

    luas_sub_start = y_start + 7
    for k in range(6):
        r = luas_sub_start + k
        a_row, b_row = t_start + k, t_start + k + 1
        ya_row, yb_row = y_start + k, y_start + k + 1
        _style_cell(ws.cell(row=r, column=1, value=seg_label), align="center")
        _style_cell(ws.cell(row=r, column=2, value=f"Sub-Luas [t{k+1}, t{k+2}]"))
        _style_cell(ws.cell(row=r, column=3, value=desc))
        for idx in range(n_cases):
            col = get_column_letter(4 + idx)
            _style_cell(
                ws.cell(
                    row=r,
                    column=4 + idx,
                    value=f"=(({col}{ya_row}+{col}{yb_row})/2)*({col}{b_row}-{col}{a_row})",
                ),
                num_format="0.0000",
            )

    luas_total_row = luas_sub_start + 6
    _style_cell(ws.cell(row=luas_total_row, column=1, value=seg_label), bold=True, align="center")
    _style_cell(ws.cell(row=luas_total_row, column=2, value=f"Luas {seg_label} [{x_min}, {x_max}]"), bold=True)
    _style_cell(ws.cell(row=luas_total_row, column=3, value=desc), bold=True)
    for idx in range(n_cases):
        col = get_column_letter(4 + idx)
        _style_cell(
            ws.cell(row=luas_total_row, column=4 + idx, value=f"=SUM({col}{luas_sub_start}:{col}{luas_sub_start+5})"),
            bold=True,
            num_format="0.0000",
        )

    momen_sub_start = luas_total_row + 1
    for k in range(6):
        r = momen_sub_start + k
        a_row, b_row = t_start + k, t_start + k + 1
        ya_row, yb_row = y_start + k, y_start + k + 1
        _style_cell(ws.cell(row=r, column=1, value=seg_label), align="center")
        _style_cell(ws.cell(row=r, column=2, value=f"Sub-Momen [t{k+1}, t{k+2}]"))
        _style_cell(ws.cell(row=r, column=3, value=desc))
        for idx in range(n_cases):
            col = get_column_letter(4 + idx)
            _style_cell(
                ws.cell(
                    row=r,
                    column=4 + idx,
                    value=(
                        f"=(({col}{b_row}-{col}{a_row})/6)*"
                        f"({col}{ya_row}*(2*{col}{a_row}+{col}{b_row})+{col}{yb_row}*({col}{a_row}+2*{col}{b_row}))"
                    ),
                ),
                num_format="0.0000",
            )

    momen_total_row = momen_sub_start + 6
    _style_cell(ws.cell(row=momen_total_row, column=1, value=seg_label), bold=True, align="center")
    _style_cell(ws.cell(row=momen_total_row, column=2, value=f"Momen {seg_label} [{x_min}, {x_max}]"), bold=True)
    _style_cell(ws.cell(row=momen_total_row, column=3, value=desc), bold=True)
    for idx in range(n_cases):
        col = get_column_letter(4 + idx)
        _style_cell(
            ws.cell(row=momen_total_row, column=4 + idx, value=f"=SUM({col}{momen_sub_start}:{col}{momen_sub_start+5})"),
            bold=True,
            num_format="0.0000",
        )
    return luas_total_row, momen_total_row


def _bangun_sheet_perhitungan_detail(wb: openpyxl.Workbook, kasus_list: Sequence[KasusUji], rules) -> DetailRowMap:
    ws = wb.create_sheet("Perhitungan Detail")
    n_cases = len(kasus_list)
    last_col = 3 + n_cases

    ws["A1"] = "Perhitungan Detail Fuzzy Mamdani & Integral Kontinu Analitik (5 Segmen)"
    _style_range(ws, 1, 1, last_col, 1, title=True, yellow=True, border=False)

    # Blok A: Identitas & Skor Kompetensi Input
    ws["A3"] = "Identitas & Skor Kompetensi Input (0 - 100)"
    _style_range(ws, 1, 3, last_col, 3, bold=True, yellow=True)

    _style_cell(ws.cell(row=4, column=1, value="Tahap"), bold=True, yellow=True, align="center")
    _style_cell(ws.cell(row=4, column=2, value="Variabel / Atribut"), bold=True, yellow=True)
    _style_cell(ws.cell(row=4, column=3, value="Himpunan / Keterangan"), bold=True, yellow=True)
    for idx, kasus in enumerate(kasus_list):
        _style_cell(ws.cell(row=4, column=4 + idx, value=kasus.kode), bold=True, yellow=True, align="center")

    id_rows = [
        (5, "Input", "Kode Kasus", "ID Kasus Uji", lambda k: k.kode, None),
        (6, "Input", "Kategori", "tegas / tumpang_tindih / batas", lambda k: k.kategori, None),
        (7, "Input", "Deskripsi", "Skenario Kasus", lambda k: k.deskripsi, None),
        (8, "Input", "Pedagogik", "Skor Kompetensi", lambda k: k.skor["pedagogik"], "0.00"),
        (9, "Input", "Profesional", "Skor Kompetensi", lambda k: k.skor["profesional"], "0.00"),
        (10, "Input", "Kepribadian", "Skor Kompetensi", lambda k: k.skor["kepribadian"], "0.00"),
        (11, "Input", "Sosial", "Skor Kompetensi", lambda k: k.skor["sosial"], "0.00"),
    ]
    for r, tahap, var_lbl, ket, getter, fmt in id_rows:
        _style_cell(ws.cell(row=r, column=1, value=tahap), align="center")
        _style_cell(ws.cell(row=r, column=2, value=var_lbl))
        _style_cell(ws.cell(row=r, column=3, value=ket))
        for idx, kasus in enumerate(kasus_list):
            _style_cell(
                ws.cell(row=r, column=4 + idx, value=getter(kasus)),
                num_format=fmt,
                align="right" if fmt else "left",
            )

    # Blok B: Tahap 1 - Fuzzifikasi (baris 14..25)
    ws["A13"] = "Tahap 1 — Fuzzifikasi (Derajat Keanggotaan Trapesium)"
    _style_range(ws, 1, 13, last_col, 13, bold=True, yellow=True)

    input_row_by_var = {"pedagogik": 8, "profesional": 9, "kepribadian": 10, "sosial": 11}
    fuzz_row: dict[tuple[str, str], int] = {}
    cur_row = DETAIL_FUZZ_START_ROW
    for var in KOMPETENSI:
        for lbl in LABELS:
            fuzz_row[(var, lbl)] = cur_row
            _style_cell(ws.cell(row=cur_row, column=1, value="Fuzzifikasi"), align="center")
            _style_cell(ws.cell(row=cur_row, column=2, value=var.capitalize()))
            _style_cell(ws.cell(row=cur_row, column=3, value=lbl), align="center")
            for idx in range(n_cases):
                col_letter = get_column_letter(4 + idx)
                x_ref = f"{col_letter}{input_row_by_var[var]}"
                _style_cell(
                    ws.cell(row=cur_row, column=4 + idx, value=_trapmf_formula(x_ref, PARAM_ROW_BY_LABEL[lbl])),
                    num_format="0.0000",
                )
            cur_row += 1

    # Blok C: Tahap 2 - Evaluasi 81 Aturan (baris 29..109)
    ws["A27"] = "Tahap 2 — Evaluasi 81 Aturan (Operator AND = MIN)"
    _style_range(ws, 1, 27, last_col, 27, bold=True, yellow=True)

    _style_cell(ws.cell(row=28, column=1, value="ID"), bold=True, yellow=True, align="center")
    _style_cell(ws.cell(row=28, column=2, value="Antecedent (Ped | Pro | Kep | Sos)"), bold=True, yellow=True)
    _style_cell(ws.cell(row=28, column=3, value="Konsekuen"), bold=True, yellow=True, align="center")
    for idx, kasus in enumerate(kasus_list):
        _style_cell(ws.cell(row=28, column=4 + idx, value=kasus.kode), bold=True, yellow=True, align="center")

    rows_by_consequent: dict[str, list[int]] = {lbl: [] for lbl in LABELS}
    for i, rule in enumerate(rules):
        r = DETAIL_RULE_START_ROW + i
        basis_r = RULE_START_ROW_BASIS + i
        rows_by_consequent[rule.consequent].append(r)

        _style_cell(ws.cell(row=r, column=1, value=f"='Basis 81 Aturan'!A{basis_r}"), num_format="0", align="center")
        _style_cell(
            ws.cell(
                row=r,
                column=2,
                value=(
                    f"='Basis 81 Aturan'!B{basis_r}&\" | \"&'Basis 81 Aturan'!C{basis_r}"
                    f"&\" | \"&'Basis 81 Aturan'!D{basis_r}&\" | \"&'Basis 81 Aturan'!E{basis_r}"
                ),
            )
        )
        _style_cell(ws.cell(row=r, column=3, value=f"='Basis 81 Aturan'!K{basis_r}"), align="center")
        for idx in range(n_cases):
            col_letter = get_column_letter(4 + idx)
            refs = ",".join(f"{col_letter}{fuzz_row[(var, lbl)]}" for var, lbl in rule.antecedent)
            _style_cell(ws.cell(row=r, column=4 + idx, value=f"=MIN({refs})"), num_format="0.0000")

    row_aturan_aktif = 110
    _style_cell(ws.cell(row=row_aturan_aktif, column=1, value="Ringkas"), bold=True, yellow=True, align="center")
    _style_cell(ws.cell(row=row_aturan_aktif, column=2, value="Jumlah Aturan Aktif (Kekuatan > 0)"), bold=True, yellow=True)
    _style_cell(ws.cell(row=row_aturan_aktif, column=3, value="Aturan"), bold=True, yellow=True, align="center")
    for idx in range(n_cases):
        col_letter = get_column_letter(4 + idx)
        _style_cell(
            ws.cell(row=row_aturan_aktif, column=4 + idx, value=f'=COUNTIF({col_letter}29:{col_letter}109,">0")'),
            bold=True,
            yellow=True,
            num_format="0",
            align="center",
        )

    # Blok D: Tahap 3 - Kekuatan Output (MAX per konsekuen, baris 113..115)
    ws["A112"] = "Tahap 3 — Agregasi Kekuatan Output (Operator MAX per Konsekuen)"
    _style_range(ws, 1, 112, last_col, 112, bold=True, yellow=True)

    strength_rows = {"Kurang": 113, "Cukup": 114, "Baik": 115}
    for lbl in LABELS:
        r = strength_rows[lbl]
        _style_cell(ws.cell(row=r, column=1, value="Agregasi"), align="center")
        _style_cell(ws.cell(row=r, column=2, value=f"Kekuatan Output {lbl}"), bold=True)
        _style_cell(ws.cell(row=r, column=3, value=lbl), align="center")
        for idx in range(n_cases):
            col_letter = get_column_letter(4 + idx)
            grouped = _group_contiguous_ranges(col_letter, rows_by_consequent[lbl])
            _style_cell(ws.cell(row=r, column=4 + idx, value=f"=MAX({grouped})"), bold=True, num_format="0.0000")

    # Blok E: Tahap 4 - Integrasi Kontinu Analitik 5 Segmen (batas dari HIMPUNAN)
    x0 = int(HIMPUNAN["Kurang"][0])
    x1 = int(HIMPUNAN["Kurang"][2])
    x2 = int(HIMPUNAN["Kurang"][3])
    x3 = int(HIMPUNAN["Baik"][0])
    x4 = int(HIMPUNAN["Baik"][1])
    x5 = int(HIMPUNAN["Baik"][3])

    ws["A117"] = (
        f"Tahap 4 — Integrasi Kontinu Analitik 5 Segmen "
        f"([{x0},{x1}], [{x1},{x2}], [{x2},{x3}], [{x3},{x4}], [{x4},{x5}])"
    )
    _style_range(ws, 1, 117, last_col, 117, bold=True, yellow=True)

    seg1_luas_row, seg1_momen_row = _bangun_segmen_datar(
        ws,
        start_row=118,
        seg_label="Segmen 1",
        desc="Datar Kurang",
        x_min=x0,
        x_max=x1,
        strength_row=strength_rows["Kurang"],
        n_cases=n_cases,
    )
    seg2_luas_row, seg2_momen_row = _bangun_segmen_transisi(
        ws,
        start_row=seg1_momen_row + 1,
        seg_label="Segmen 2",
        desc="Transisi Kurang-Cukup",
        x_min=x1,
        x_max=x2,
        w_left_row=strength_rows["Kurang"],
        w_right_row=strength_rows["Cukup"],
        n_cases=n_cases,
    )
    seg3_luas_row, seg3_momen_row = _bangun_segmen_datar(
        ws,
        start_row=seg2_momen_row + 1,
        seg_label="Segmen 3",
        desc="Datar Cukup",
        x_min=x2,
        x_max=x3,
        strength_row=strength_rows["Cukup"],
        n_cases=n_cases,
    )
    seg4_luas_row, seg4_momen_row = _bangun_segmen_transisi(
        ws,
        start_row=seg3_momen_row + 1,
        seg_label="Segmen 4",
        desc="Transisi Cukup-Baik",
        x_min=x3,
        x_max=x4,
        w_left_row=strength_rows["Cukup"],
        w_right_row=strength_rows["Baik"],
        n_cases=n_cases,
    )
    seg5_luas_row, seg5_momen_row = _bangun_segmen_datar(
        ws,
        start_row=seg4_momen_row + 1,
        seg_label="Segmen 5",
        desc="Datar Baik",
        x_min=x4,
        x_max=x5,
        strength_row=strength_rows["Baik"],
        n_cases=n_cases,
    )

    # Blok F: Tahap 5 - Defuzzifikasi Centroid & Klaster Kinerja
    defuzz_hdr = seg5_momen_row + 2
    ws.cell(row=defuzz_hdr, column=1, value="Tahap 5 — Defuzzifikasi Centroid & Penetapan Klaster Kinerja")
    _style_range(ws, 1, defuzz_hdr, last_col, defuzz_hdr, bold=True, yellow=True)

    r_luas = defuzz_hdr + 1
    r_momen = defuzz_hdr + 2
    r_cent = defuzz_hdr + 3
    r_mu_k = defuzz_hdr + 4
    r_mu_c = defuzz_hdr + 5
    r_mu_b = defuzz_hdr + 6
    r_lbl = defuzz_hdr + 7
    r_kode = defuzz_hdr + 8

    summary_specs: list[tuple[int, str, str, str, bool, str | None, Callable[[str], str]]] = [
        (
            r_luas,
            "Total",
            "Total Luas Agregat",
            "5 Segmen",
            True,
            "0.000000",
            lambda col: f"=SUM({col}{seg1_luas_row},{col}{seg2_luas_row},{col}{seg3_luas_row},{col}{seg4_luas_row},{col}{seg5_luas_row})",
        ),
        (
            r_momen,
            "Total",
            "Total Momen Pertama",
            "5 Segmen",
            True,
            "0.000000",
            lambda col: f"=SUM({col}{seg1_momen_row},{col}{seg2_momen_row},{col}{seg3_momen_row},{col}{seg4_momen_row},{col}{seg5_momen_row})",
        ),
        (
            r_cent,
            "Defuzzifikasi",
            "Centroid Kontinu (Excel)",
            "Momen / Luas",
            True,
            "0.000000",
            lambda col: f"=IF({col}{r_luas}>0,{col}{r_momen}/{col}{r_luas},50)",
        ),
        (
            r_mu_k,
            "Derajat Output",
            "Derajat keanggotaan pada Centroid",
            "Kurang",
            False,
            "0.0000",
            lambda col: _trapmf_formula(f"{col}{r_cent}", PARAM_ROW_BY_LABEL["Kurang"]),
        ),
        (
            r_mu_c,
            "Derajat Output",
            "Derajat keanggotaan pada Centroid",
            "Cukup",
            False,
            "0.0000",
            lambda col: _trapmf_formula(f"{col}{r_cent}", PARAM_ROW_BY_LABEL["Cukup"]),
        ),
        (
            r_mu_b,
            "Derajat Output",
            "Derajat keanggotaan pada Centroid",
            "Baik",
            False,
            "0.0000",
            lambda col: _trapmf_formula(f"{col}{r_cent}", PARAM_ROW_BY_LABEL["Baik"]),
        ),
        (
            r_lbl,
            "Klasifikasi",
            "Label Klaster Kinerja (Excel)",
            "MAX(μ)",
            True,
            None,
            lambda col: f'=IF(AND({col}{r_mu_k}>={col}{r_mu_c},{col}{r_mu_k}>={col}{r_mu_b}),"Kurang",IF({col}{r_mu_c}>={col}{r_mu_b},"Cukup","Baik"))',
        ),
        (
            r_kode,
            "Klasifikasi",
            "Kode Klaster (Excel)",
            "1 / 3 / 4",
            True,
            "0",
            lambda col: f"=IF({col}{r_lbl}=\"Kurang\",'Basis 81 Aturan'!$G$5,IF({col}{r_lbl}=\"Cukup\",'Basis 81 Aturan'!$G$6,'Basis 81 Aturan'!$G$7))",
        ),
    ]
    for r, tahap, desc, ket, is_yellow, fmt, formula_fn in summary_specs:
        _style_cell(ws.cell(row=r, column=1, value=tahap), bold=is_yellow, yellow=is_yellow, align="center")
        _style_cell(ws.cell(row=r, column=2, value=desc), bold=is_yellow, yellow=is_yellow)
        _style_cell(ws.cell(row=r, column=3, value=ket), bold=is_yellow, yellow=is_yellow, align="center")
        for idx in range(n_cases):
            col = get_column_letter(4 + idx)
            _style_cell(
                ws.cell(row=r, column=4 + idx, value=formula_fn(col)),
                bold=is_yellow,
                yellow=is_yellow,
                num_format=fmt,
                align="center" if r in (r_lbl, r_kode) else "right",
            )

    ws.column_dimensions["A"].width = 14
    ws.column_dimensions["B"].width = 36
    ws.column_dimensions["C"].width = 24
    for idx in range(n_cases):
        ws.column_dimensions[get_column_letter(4 + idx)].width = 18
    ws.freeze_panes = "D5"

    return DetailRowMap(
        row_aturan_aktif=row_aturan_aktif,
        row_centroid=r_cent,
        row_label=r_lbl,
        row_klaster=r_kode,
    )


def _bangun_sheet_ringkasan(
    wb: openpyxl.Workbook,
    kasus_list: Sequence[KasusUji],
    detail_rows: DetailRowMap,
) -> None:
    ws = wb.create_sheet("Ringkasan Perbandingan")
    n_cases = len(kasus_list)
    last_col = 19  # A..S

    ws["A1"] = "Ringkasan Perbandingan: Integral Kontinu Excel vs. Aplikasi Mamdani (201 Titik)"
    _style_range(ws, 1, 1, last_col, 1, title=True, yellow=True, border=False)

    ws["A3"] = "Metrik Verifikasi Keseluruhan"
    _style_range(ws, 1, 3, 6, 3, bold=True, yellow=True)

    kpi_headers = [
        "Jumlah Kasus Uji",
        "% Kecocokan Label",
        "% Kecocokan Klaster",
        "MAE (Mean Absolute Error)",
        "RMSE (Root Mean Square Error)",
        "Selisih Maksimum",
    ]
    for idx, h in enumerate(kpi_headers, start=1):
        _style_cell(ws.cell(row=4, column=idx, value=h), bold=True, yellow=True, align="center")

    start_row = 8
    end_row = start_row + n_cases - 1
    kpi_formulas = [
        (f"=COUNT(A{start_row}:A{end_row})", "0"),
        (f'=COUNTIF(R{start_row}:R{end_row},"COCOK")/A5', "0.0%"),
        (f'=COUNTIF(S{start_row}:S{end_row},"COCOK")/A5', "0.0%"),
        (f"=AVERAGE(P{start_row}:P{end_row})", "0.0000"),
        (f"=SQRT(AVERAGE(Q{start_row}:Q{end_row}))", "0.0000"),
        (f"=MAX(P{start_row}:P{end_row})", "0.0000"),
    ]
    for idx, (formula, fmt) in enumerate(kpi_formulas, start=1):
        _style_cell(ws.cell(row=5, column=idx, value=formula), bold=True, yellow=True, num_format=fmt, align="center")

    table_headers = [
        "No",
        "Kode",
        "Kategori",
        "Deskripsi",
        "Pedagogik",
        "Profesional",
        "Kepribadian",
        "Sosial",
        "Aturan Aktif",
        "Centroid Kontinu (Excel)",
        "Label (Excel)",
        "Klaster (Excel)",
        "Skor Aplikasi (201 Titik)",
        "Label (Aplikasi)",
        "Klaster (Aplikasi)",
        "Selisih Absolut",
        "Selisih Kuadrat",
        "Status Label",
        "Status Klaster",
    ]
    for idx, h in enumerate(table_headers, start=1):
        _style_cell(ws.cell(row=7, column=idx, value=h), bold=True, yellow=True, align="center")

    for i, kasus in enumerate(kasus_list):
        r = start_row + i
        d_col = get_column_letter(4 + i)
        app_res = hitung_fuzzy(kasus.skor)
        d_sheet = "'Perhitungan Detail'"

        row_vals = [
            (i + 1, "0", "center"),
            (f"={d_sheet}!{d_col}5", None, "center"),
            (f"={d_sheet}!{d_col}6", None, "center"),
            (f"={d_sheet}!{d_col}7", None, "left"),
            (f"={d_sheet}!{d_col}8", "0.00", "right"),
            (f"={d_sheet}!{d_col}9", "0.00", "right"),
            (f"={d_sheet}!{d_col}10", "0.00", "right"),
            (f"={d_sheet}!{d_col}11", "0.00", "right"),
            (f"={d_sheet}!{d_col}{detail_rows.row_aturan_aktif}", "0", "center"),
            (f"={d_sheet}!{d_col}{detail_rows.row_centroid}", "0.0000", "right"),
            (f"={d_sheet}!{d_col}{detail_rows.row_label}", None, "center"),
            (f"={d_sheet}!{d_col}{detail_rows.row_klaster}", "0", "center"),
            (app_res["skor_fuzzy"], "0.000", "right"),
            (app_res["label"], None, "center"),
            (app_res["klaster"], "0", "center"),
            (f"=ABS(J{r}-M{r})", "0.0000", "right"),
            (f"=(J{r}-M{r})^2", "0.000000", "right"),
            (f'=IF(K{r}=N{r},"COCOK","BEDA")', None, "center"),
            (f'=IF(L{r}=O{r},"COCOK","BEDA")', None, "center"),
        ]
        for col_idx, (val, fmt, align) in enumerate(row_vals, start=1):
            _style_cell(ws.cell(row=r, column=col_idx, value=val), num_format=fmt, align=align)

    col_widths = {
        1: 6,
        2: 10,
        3: 16,
        4: 40,
        5: 12,
        6: 12,
        7: 12,
        8: 12,
        9: 12,
        10: 22,
        11: 14,
        12: 14,
        13: 22,
        14: 16,
        15: 16,
        16: 16,
        17: 16,
        18: 14,
        19: 14,
    }
    for col_idx, width in col_widths.items():
        ws.column_dimensions[get_column_letter(col_idx)].width = width
    ws.freeze_panes = "E8"


def buat_workbook_pengujian(output_path: Path, kasus_list: Sequence[KasusUji]) -> Path:
    """Bangkitkan workbook verifikasi `pengujian_fuzzy.xlsx` secara deterministik."""
    output_path = Path(output_path)
    output_path.parent.mkdir(parents=True, exist_ok=True)

    rules = buat_aturan()
    wb = openpyxl.Workbook()
    _bangun_sheet_basis_aturan(wb, rules)
    detail_rows = _bangun_sheet_perhitungan_detail(wb, kasus_list, rules)
    _bangun_sheet_ringkasan(wb, kasus_list, detail_rows)

    wb.save(output_path)
    return output_path


def main() -> None:
    from tests.fuzzy_verifikasi_ref import DATASET_30_KASUS

    repo_root = Path(__file__).resolve().parents[3]
    default_out = repo_root / "docs" / "pengujian_fuzzy.xlsx"

    parser = argparse.ArgumentParser(description="Generator workbook verifikasi fuzzy Mamdani EDOM.")
    parser.add_argument("--output", type=Path, default=default_out, help="Path file output .xlsx")
    args = parser.parse_args()

    kasus_wakil = [k for k in DATASET_30_KASUS if k.kode in KASUS_WAKIL_KODE]
    out = buat_workbook_pengujian(args.output, kasus_wakil)
    print(f"Generated {out} ({len(kasus_wakil)} kasus uji)")


if __name__ == "__main__":
    main()
