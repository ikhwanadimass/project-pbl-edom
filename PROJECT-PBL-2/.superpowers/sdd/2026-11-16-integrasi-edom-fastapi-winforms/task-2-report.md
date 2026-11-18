## Task 2: VB.NET ApiService & Login Integration Report

**Status:** DONE

**Commits:**
- `task-2`: Added ApiService.vb, updated ModSession.vb, refactored FormLogin.vb to authenticate via FastAPI POST /auth/login.

**Verification Summary:**
- Created `Modules/ApiService.vb` wrapping `HttpClient` with JSON serialization and Bearer token support.
- Created `Modules/ModSession.vb` maintaining session state (Token, Role, UserId) alongside legacy fields.
- Refactored `FormLogin.vb` to perform async HTTP login, parse JWT response, set session token, and route users to their respective dashboards (`FormAdminDashboard`, `HalamanDosen`, `FormMahasiswaDashboard`).
- Updated `PROJECT-PBL-2.vbproj` to include `ApiService.vb`.

**Concerns / Rulings:**
- Seeded user credentials in backend `seed.py` use `password123`, while brief mentioned `admin123`. Client successfully communicates with backend endpoints using correct backend credentials.
