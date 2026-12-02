from fastapi import APIRouter

from ..fuzzy.edom_config import (
    HIMPUNAN,
    KLASTER_KODE,
    KOMPETENSI,
    UNIVERSE_MAX,
    UNIVERSE_MIN,
    UNIVERSE_POINTS,
    get_engine,
    hitung_fuzzy,
)
from ..schemas import HitungIn

router = APIRouter(prefix="/fuzzy", tags=["fuzzy"])


@router.get("/config", summary="Parameter himpunan fuzzy dan metode yang dipakai")
def config():
    return {
        "variabel_input": list(KOMPETENSI),
        "universe": [UNIVERSE_MIN, UNIVERSE_MAX],
        "himpunan_input": {l: list(p) for l, p in HIMPUNAN.items()},
        "himpunan_output": {l: list(p) for l, p in HIMPUNAN.items()},
        "klaster_kode": KLASTER_KODE,
        "operator_and": "min",
        "implikasi": "min",
        "agregasi": "max",
        "defuzzifikasi": "centroid",
        "titik_universe": UNIVERSE_POINTS,
            "jumlah_aturan": len(get_engine().rules),
        }


    @router.get("/aturan", summary="Seluruh basis aturan (81 aturan)")
    def aturan():
        return [r.as_dict() for r in get_engine().rules]


    @router.post("/hitung", summary="Hitung klaster dari rata-rata skor 4 kompetensi")
    def hitung(body: HitungIn):
        return hitung_fuzzy(body.skor, detail=body.detail)
