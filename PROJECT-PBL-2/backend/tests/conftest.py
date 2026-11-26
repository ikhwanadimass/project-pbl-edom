import pytest
from fastapi.testclient import TestClient
from sqlalchemy.orm import sessionmaker

from app.database import get_db, make_engine
from app.main import app
from app.models import Base
from app.seed import seed_all


@pytest.fixture()
def env():
    """Database SQLite in-memory ter-seed dengan override get_db untuk setiap test."""
    engine = make_engine("sqlite://")
    Base.metadata.create_all(engine)
    Session = sessionmaker(bind=engine, autoflush=False, expire_on_commit=False)
    with Session() as s:
        seed_all(s)

    def override():
        db = Session()
        try:
            yield db
        finally:
            db.close()

    app.dependency_overrides[get_db] = override
    yield TestClient(app), Session
    app.dependency_overrides.clear()
    engine.dispose()


@pytest.fixture()
def client(env):
    """TestClient FastAPI yang terhubung ke database SQLite in-memory ter-seed."""
    test_client, _ = env
    return test_client


@pytest.fixture()
def seeded_env(env):
    """Alias fixture env (TestClient, Session) untuk kompatibilitas test seeder."""
    return env
