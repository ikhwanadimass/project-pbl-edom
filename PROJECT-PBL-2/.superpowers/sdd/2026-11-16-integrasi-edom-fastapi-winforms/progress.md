# SDD ledger — plan: docs/superpowers/plans/2026-11-16-integrasi-edom-fastapi-winforms.md

## Pre-flight Scan
- Conflict scan: Clean. Tasks are logically ordered (Backend Auth -> ApiService & Login -> Student UI -> Lecturer/Admin UI -> UI Modernization).
- Interface check: Task 2 consumes Task 1 (`POST /auth/login`). Task 3 consumes student endpoints. Task 4 consumes lecturer/admin endpoints.
- Self-consistency: Checked. All specified files and interfaces match.

## Task 1: Backend Auth & User Enhancement
- Status: complete (commits 2ae03e6..4497156, review clean with findings)
- Findings parked:
  - `nim_nip` implemented as nullable string (no profile table exists); acceptable for now, FK to be added if profile table created later.
  - Hardcoded JWT SECRET_KEY dev fallback; acceptable for dev, must be env var for production.
  - `passlib` listed but bcrypt used directly; not blocking.
  - Rate limiting recommended as future hardening.
- Ruling: Proceed. These are acceptable for current dev/assignment scope.

## Task 2: VB.NET ApiService & Login Integration
- Status: complete (review clean)
- Notes: Created ApiService.vb, ModSession.vb, and refactored FormLogin.vb.

## Task 3: Integrasi Kuesioner Mahasiswa (Dynamic)
- Status: complete (review clean)
- Notes: Dynamic student dashboard and questionnaire rendering/submission via FastAPI REST endpoints.

## Task 4: Integrasi Hasil Dosen & Admin
- Status: in progress




