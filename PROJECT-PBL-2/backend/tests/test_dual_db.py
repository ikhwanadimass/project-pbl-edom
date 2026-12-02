from pathlib import Path

from fastapi.testclient import TestClient
from sqlalchemy.dialects import mssql, mysql
from sqlalchemy.schema import CreateTable

from app.database import make_engine
from app.main import app
from app.models import Base

BACKEND_DIR = Path(__file__).resolve().parent.parent


def test_dual_database_engines_and_ddl_compile():
    mysql_engine = make_engine("mysql+pymysql://root:@localhost:3306/db_pbl")
    mssql_engine = make_engine(
        "mssql+pyodbc://@localhost/db_pbl?driver=ODBC+Driver+18+for+SQL+Server&trusted_connection=yes"
    )

    assert mysql_engine.dialect.name == "mysql"
    assert mssql_engine.dialect.name == "mssql"

    for table in Base.metadata.sorted_tables:
        mysql_ddl = str(CreateTable(table).compile(dialect=mysql.dialect()))
        mssql_ddl = str(CreateTable(table).compile(dialect=mssql.dialect()))
        assert table.name in mysql_ddl
        assert table.name in mssql_ddl


def test_mysql_schema_script_defines_all_tables():
    mysql_sql_path = BACKEND_DIR / "database" / "db_pbl_mysql.sql"
    assert mysql_sql_path.is_file(), "database/db_pbl_mysql.sql harus tersedia"

    content = mysql_sql_path.read_text(encoding="utf-8").lower()
    expected_tables = [*Base.metadata.tables.keys(), "users", "edom"]
    for table_name in expected_tables:
        assert f"create table if not exists {table_name}" in content
    assert "information_schema.columns" in content
    assert "add column nama" in content


def test_sql_scripts_include_complete_idempotent_seeds():
    for filename in ("db_pbl.sql", "db_pbl_mysql.sql"):
        sql_path = BACKEND_DIR / "database" / filename
        assert sql_path.is_file()
        content = sql_path.read_text(encoding="utf-8").lower()
        for table_name in (
            "prodi",
            "kelas",
            "dosen",
            "mahasiswa",
            "mata_kuliah",
            "periode_edom",
            "kompetensi",
            "pengaturan",
            "kuesioner",
            "pertanyaan",
            "penugasan",
        ):
            assert f"into {table_name}" in content or f"into dbo.{table_name}" in content, (
                f"{filename} harus memuat seed untuk {table_name}"
            )
        assert "2026/2027-ganjil" in content
        assert "kuisioner_open" in content
        assert "toleransi terhadap keberagaman mahasiswa" in content
        assert "check (nilai between 1 and 5)" in content
        assert "check (nilai between 1 and 3)" not in content
        assert "check_constraints" in content


def test_env_example_documents_both_dialects():
    env_example = BACKEND_DIR / ".env.example"
    assert env_example.is_file(), ".env.example harus tersedia"

    content = env_example.read_text(encoding="utf-8")
    assert "mssql+pyodbc://" in content
    assert "mysql+pymysql://" in content
    assert "ADMIN_API_KEY=" in content
    assert "DEFAULT_SEMESTER=" in content


def test_fastapi_lifespan_startup_and_health(tmp_path, monkeypatch):
    db_file = tmp_path / "startup_test.db"
    test_engine = make_engine(f"sqlite:///{db_file}")

    from sqlalchemy.orm import sessionmaker
    import app.main as main_module

    test_session = sessionmaker(bind=test_engine, autoflush=False, expire_on_commit=False)
    monkeypatch.setattr(main_module, "engine", test_engine)
    monkeypatch.setattr(main_module, "SessionLocal", test_session)

    with TestClient(app) as client:
        resp = client.get("/health")
        assert resp.status_code == 200
        assert resp.json() == {"status": "ok"}

    from sqlalchemy import inspect, select
    from app.models import Kompetensi, Kuesioner, Pengaturan, Pertanyaan, User

    assert set(Base.metadata.tables.keys()).issubset(set(inspect(test_engine).get_table_names()))
    with test_session() as db:
        assert db.query(Kompetensi).count() == 4
        assert db.query(Pertanyaan).count() == 27
        assert db.scalar(select(Kuesioner).where(Kuesioner.status == "aktif")) is not None
        pengaturan = db.get(Pengaturan, "kuisioner_open")
        assert pengaturan is not None and pengaturan.value == "true"
        assert db.query(User).count() >= 3

    test_engine.dispose()
