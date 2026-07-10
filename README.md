# Notes Application

A full-stack notes app Technology Stack.

- **Frontend:** Vue 3 + TypeScript + Tailwind CSS (Vite, Pinia, Vue Router, Axios)
- **Backend:** ASP.NET Core 8 Web API (C#), JWT authentication, Dapper for data access
- **Database:** SQL Server

## Sample account

On startup, the API automatically seeds one sample account if it doesn't already exist, so you can log in right away without registering first:

- **Username:** `veasna`
- **Email:** `veasna@gmail.com`
- **Password:** `Pa$$0rd#`

This runs via `DbSeeder.SeedAsync` in `Program.cs` (uses the same BCrypt hashing as normal registration) and is safe to leave in place — it's a no-op once the user already exists.

## Features

- Register / log in (JWT-based auth); each user only sees, edits, and deletes their own notes
- Create notes (title required, content optional); `CreatedAt` / `UpdatedAt` are set server-side
- List notes (title + creation date), with search (title & content) and sorting (title, created, updated — asc/desc)
- View full note details
- Edit a note (title/content); `UpdatedAt` refreshes automatically
- Delete a note
- Responsive UI built with Tailwind

## Project layout

```
backend/NotesApi/        ASP.NET Core Web API
  Controllers/           AuthController, NotesController
  Services/               Auth + JWT token generation
  Repositories/          Dapper-based data access
  Models/, DTOs/
  Data/schema.sql        SQL Server schema (Users, Notes)
  Dockerfile

frontend/notes-app/      Vue 3 + TS + Tailwind SPA
  src/views/              Login, Register, Notes list, Note detail/edit
  src/stores/             Pinia stores (auth, notes)
  src/services/api.ts     Axios instance with JWT interceptor
  src/router/             Routes + auth guard
  Dockerfile
  nginx.conf              Serves the built SPA, proxies /api to the api container

docker/wait-for-db.sh    Waits for SQL Server, then applies schema.sql (used by db-init)
docker-compose.yml       Wires up db, db-init, api, web
.env.example             Template for SA_PASSWORD / JWT_KEY
```

## Run everything with Docker

This spins up SQL Server, applies the schema, and starts both the API and the frontend — nothing needs to be installed locally except Docker.

1. Copy the env template and fill in real secrets:
   ```bash
   cp .env.example .env
   ```
   Edit `.env` and set `SA_PASSWORD` (SQL Server's `sa` password — 8+ chars with upper/lower/digit/symbol) and `JWT_KEY` (32+ random characters).

2. Build and start everything:
   ```bash
   docker compose up --build
   ```
   This starts, in order:
   - `db` — SQL Server 2022
   - `db-init` — a one-shot job that waits for `db` to accept connections and applies `schema.sql`, then exits
   - `api` — the ASP.NET Core backend, waits for `db-init` to finish successfully
   - `web` — the Vue app built and served by nginx, which proxies `/api/*` to `api`

3. Open the app at **http://localhost:5173**. The API is also reachable directly at `http://localhost:8080`.

4. Stop everything with `docker compose down`. Add `-v` to also delete the SQL Server data volume (`docker compose down -v`) if you want a clean database next time.

**Notes on the Docker setup:**
- `db`'s data persists in a named volume (`mssql_data`), so notes survive `docker compose down` (without `-v`) and container rebuilds.
- The frontend container talks to the backend over the internal Docker network (`api:8080`), proxied through nginx — the browser only ever calls the frontend's own origin, so no CORS setup is needed inside Docker (CORS is still configured for local `npm run dev` use, see `Cors:AllowedOrigins` above).
- To rebuild after code changes: `docker compose up --build`.
- To view logs for one service: `docker compose logs -f api` (or `web`, `db`, `db-init`).

## Backend setup (without Docker)

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download) and a running SQL Server instance.

1. Create the database schema:
   ```bash
   sqlcmd -S localhost -U sa -P YourStrong!Passw0rd -i backend/NotesApi/Data/schema.sql
   ```
   (Or run a local SQL Server in Docker: `docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong!Passw0rd" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest`)

2. Update `backend/NotesApi/appsettings.json`:
   - `ConnectionStrings:DefaultConnection` to match your SQL Server instance
   - `Jwt:Key` to a long random secret (32+ characters) — **required**, don't ship the placeholder

3. Run the API:
   ```bash
   cd backend/NotesApi
   dotnet restore
   dotnet run
   ```
   By default it listens on `https://localhost:7080` (check the console output for the exact port) with Swagger UI at `/swagger`.

## Frontend setup (without Docker)

Requires [Node.js](https://nodejs.org) 18+.

```bash
cd frontend/notes-app
npm install
npm run dev
```

The dev server runs at `http://localhost:5173` and proxies `/api` requests to the backend (configured in `vite.config.ts` — update the `target` if your API runs on a different port).

## Notes on the implementation

- Passwords are hashed with BCrypt; never stored in plain text.
- JWT tokens are validated on every `/api/notes` request; the user id is read from the token, so requests can't act on another user's notes even if an id is guessed.
- Sorting is done via a column whitelist in `NoteRepository` to avoid SQL injection through the `sortBy` parameter.
- The frontend stores the JWT in `localStorage` and attaches it to every API call; a 401 response clears the session and redirects to `/login`.
