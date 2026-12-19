Here is an end-to-end architecture model showing how your **React (`web-auth-ui`) frontend**, **ASP.NET Core (`WebApplicationTest`) backend**, **EF Core ORM**, and **SQLite (`app.db`) BLOB storage** fit together—both at **migration/build time** and at **runtime** across machines.

---

### 1. Component Architecture Diagram

```mermaid
flowchart TB
    subgraph Linux["Linux Client Machine (e.g. 192.168.1.7)"]
        Browser["Browser\n(e.g. http://localhost:5173 or :5173)"]
        Vite["Vite Dev Server (web-auth-ui)\nApp.jsx (useEffect + fetch)"]
        Browser <--> Vite
    end

    subgraph Windows["Windows Host Machine (e.g. 192.168.1.14)"]
        subgraph Kestrel["ASP.NET Core Web API (WebApplicationTest)"]
            Launch["launchSettings.json\n(0.0.0.0:7141 HTTPS / 0.0.0.0:5042 HTTP)"]
            Pipeline["Middleware Pipeline\nUseHttpsRedirection -> UseCors('ReactDevClient')\n-> UseAuthentication -> UseAuthorization"]
            PaintingsCtrl["PaintingsController\nGET /api/Paintings/featured\nGET /api/Paintings/{id}/image"]
            AuthLayer["AuthController, AuthService,\nIAuthenticator, IUserRoleStore"]
            EFCore["EF Core ORM\nAppDbContext / SqliteAppDbContext\n(ConfigureUsers, ConfigurePaintings)"]
        end

        subgraph EFCli["Design-Time Tooling (dotnet ef)"]
            Snapshot["Migrations/Sqlite\n(*_AddPaintingsBlob.cs &\nSqliteAppDbContextModelSnapshot.cs)"]
        end

        SQLite[("SQLite Database (app.db)\n- Users table\n- Paintings table (BLOB ImageData)\n- __EFMigrationsHistory")]
    end

    Browser -- "Cross-Origin HTTPS/HTTP\n(GET /api/Paintings/featured)" --> Launch
    Launch --> Pipeline
    Pipeline --> PaintingsCtrl
    Pipeline --> AuthLayer
    PaintingsCtrl --> EFCore
    AuthLayer --> EFCore
    EFCore -- "SQL Queries & BLOB Reads/Writes" --> SQLite

    EFCli -- "Diffs Model vs Snapshot &\nGenerates Migration" --> EFCore
    EFCli -- "Applies Up() & Updates\n__EFMigrationsHistory" --> SQLite

```

#### Key Component Responsibilities

* **EF Core Model & `SqliteAppDbContext`:** Your C# abstraction of tables (`AppUser`, `Painting`), column rules, and seeded BLOB data (`ConfigurePaintings` called from `OnModelCreating`).
* **`dotnet ef` & `Migrations/Sqlite`:** Compares your current `SqliteAppDbContext` model against the last snapshot (`SqliteAppDbContextModelSnapshot.cs`), generates migration code, and applies `Up()` changes to `app.db`.
* **SQLite (`app.db`):** The actual relational database engine and file storing rows, primary keys, and binary `BLOB` (`byte[]`) image data.
* **Kestrel & CORS (`Program.cs` + `launchSettings.json`):** Listens on `0.0.0.0` across ports `7141`/`5042` and allows approved React origins via `ReactDevClient` before authentication/authorization middleware runs.
* **React Landing UI (`App.jsx`):** Runs in the browser on your Linux machine, fetches `/api/Paintings/featured` via `fetch`, and renders the BLOB paintings.

---

### 2. End-to-End Sequence Diagram (Migration + Landing Page Load)

```mermaid
sequenceDiagram
    autonumber
    actor Dev as Developer (Windows)
    participant CLI as dotnet ef CLI
    participant Model as SqliteAppDbContext & Model
    participant DB as SQLite (app.db)
    actor User as Visitor / Browser (Linux)
    participant React as React App (App.jsx)
    participant API as ASP.NET Core API (Windows)

    Note over Dev,DB: Phase 1: Schema & BLOB Seed Transition (Design / Migration Time)
    Dev->>Model: Define Painting entity, DbSet<Painting>, & ConfigurePaintings()
    Dev->>CLI: dotnet ef migrations add AddPaintingsBlob --context SqliteAppDbContext -o Migrations/Sqlite
    CLI->>Model: Build model & compare against SqliteAppDbContextModelSnapshot
    CLI-->>Dev: Generate migration file + updated snapshot
    Dev->>CLI: dotnet ef database update --context SqliteAppDbContext
    CLI->>DB: Check __EFMigrationsHistory & run Up() (CREATE TABLE Paintings, INSERT 2 BLOB rows)
    DB-->>CLI: Migration recorded & committed

    Note over User,DB: Phase 2: Landing Page Render (Runtime)
    User->>React: Open web-auth-ui in browser
    React->>React: useEffect() triggers loadFeaturedPaintings()
    React->>API: GET https://<WINDOWS_IP>:7141/api/Paintings/featured (Origin: http://...:5173)
    API->>API: Kestrel & UseCors("ReactDevClient") validate origin/headers
    API->>Model: Query Paintings where IsDefaultFeatured == true (Take 2)
    Model->>DB: SELECT SQL & read ImageData BLOB + ImageContentType
    DB-->>Model: Return 2 rows + byte[] BLOBs
    Model-->>API: Return projected DTOs (e.g. data:image/png;base64,...)
    API-->>React: 200 OK (JSON array of featured paintings)
    React->>User: Render 2 painting cards (<img src={painting.imageUrl} />)

```

---

### How to Trace Any Issue Across This Flow

1. **Missing table or seed rows in `app.db`:** Check Phase 1—confirm `SqliteAppDbContext` was targeted, the migration exists in `Migrations/Sqlite`, and `dotnet ef database update` applied cleanly.
2. **Request never reaches `PaintingsController` from Linux:** Check Phase 2 steps 3–4—confirm Windows Kestrel binds to `0.0.0.0` / LAN IP, firewall allows the port, HTTPS cert trust is handled, and `ReactDevClient` CORS includes the frontend origin.
3. **Images don't show on the landing page:** Check step 9—confirm `ImageContentType` and non-empty `ImageData` bytes are returned and bound to `<img src={...} />`.
