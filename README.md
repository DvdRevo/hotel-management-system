# Hotel Management System

A hotel management web application built with **C#, ASP.NET Core MVC, ASP.NET Core Web API and SQL Server**. Staff can manage hotels, rooms, clients, employees and reservations, and export reports to CSV, TXT or PDF.

It was built as the final team project for *Programación I* (Systems Engineering, Universidad Mariano Gálvez de Guatemala, May 2026) and polished after the course for this portfolio (see [Post-course improvements](#post-course-improvements)).

## Architecture

The system has three layers. The web app never touches the database directly: every operation goes through the REST API.

```mermaid
flowchart LR
    U[Hotel staff<br/>browser] --> MVC[HotelMVC<br/>ASP.NET Core MVC<br/>Razor views + Bootstrap]
    MVC -- HTTP / JSON --> API[HotelAPI<br/>ASP.NET Core Web API<br/>Swagger]
    API -- ADO.NET<br/>parameterized SQL --> DB[(SQL Server<br/>DB_HotelProyecto)]
```

During the course the three layers ran on three machines on the same network (SQL Server in Docker on a Mac, the API on one Windows PC, the web app on another), so the API address is configurable.

## Features

- **Login** with hashed passwords and cookie authentication: every page requires a signed-in user.
- **CRUD** for hotels, rooms, room types, clients and employees.
- **Reservations:** the total is calculated from the room type's nightly rate × number of nights, and the room is marked *Ocupada* (occupied). Deleting a reservation frees the room again.
- **Room availability:** filter rooms by status (*Disponible*, *Ocupada*, *Mantenimiento*).
- **Reports:** export any table to CSV, TXT or PDF (generated with QuestPDF); several tables download as a ZIP.
- **Swagger UI** to explore and test the API, plus a `/health` endpoint for monitoring.

## Tech stack

| Layer | Technology |
|---|---|
| Web app | ASP.NET Core MVC (.NET 10), Razor, Bootstrap, jQuery validation, `IHttpClientFactory`, cookie authentication |
| API | ASP.NET Core Web API (.NET 10), ADO.NET (`Microsoft.Data.SqlClient`), Swagger (Swashbuckle), health checks |
| Database | SQL Server 2022 (T-SQL), role-based permissions |
| Reports | QuestPDF |
| Tooling | Docker Compose, Git, Visual Studio / VS Code |

## Database

```mermaid
erDiagram
    Hotel ||--o{ Habitacion : has
    TipoHabitacion ||--o{ Habitacion : defines
    Hotel ||--o{ Reservacion : receives
    Cliente ||--o{ Reservacion : makes
    Empleado ||--o{ Reservacion : registers
    Reservacion ||--|{ DetalleReservacion : contains
    Habitacion ||--o{ DetalleReservacion : booked_in
```

`database/01_schema.sql` creates the database, the tables with foreign keys, and SQL logins with role-based permissions (administrators: `db_owner`; supervisor: read/insert/update; employees: read/insert). `database/02_seed.sql` loads demo data.

## API endpoints

| Resource | Endpoints |
|---|---|
| Health | `GET /health` |
| Login | `POST /api/Login` |
| Hotel | `GET /api/Hotel` · `GET /api/Hotel/{id}` · `POST /api/Hotel` · `PUT /api/Hotel/{id}` · `DELETE /api/Hotel/{id}` |
| Cliente | `GET /api/Cliente` · `GET /api/Cliente/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` |
| Empleado | `GET /api/Empleado` · `GET /api/Empleado/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` |
| Habitacion | `GET /api/Habitacion` · `GET /disponibles?idHotel=` · `GET /porEstado?estado=` · `GET /tipos` · `GET /pisos/{idHotel}` · `GET /numerosDisponibles/{idHotel}` · `GET /editar/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` |
| Reservacion | `GET /api/Reservacion` · `GET /{id}` · `GET /detalles` · `GET /editar/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` |

Ready-to-run sample requests are in [`src/HotelAPI/HotelAPI.http`](src/HotelAPI/HotelAPI.http).

## Getting started

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download) and Docker Desktop (or your own SQL Server).

**1. Start SQL Server and create the database**

```bash
cp .env.example .env          # then set a strong SA_PASSWORD in .env
docker compose up -d          # SQL Server + runs database/01_schema.sql and 02_seed.sql
```

**2. Run the API** (http://localhost:5190, Swagger at `/swagger`)

```bash
cd src/HotelAPI
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=DB_HotelProyecto;User Id=sa;Password=<your SA_PASSWORD>;Encrypt=False;TrustServerCertificate=True"
dotnet run --launch-profile http
```

**3. Run the web app** (in a second terminal)

```bash
cd src/HotelMVC
dotnet run
```

Open the URL shown in the terminal and sign in with the demo user **admin / Admin123!**.

The connection string is never stored in `appsettings.json`. On a server, use the `ConnectionStrings__DefaultConnection` environment variable instead of user-secrets. If the API runs on another machine, set `ApiSettings:BaseUrl` in `src/HotelMVC/appsettings.json` (or `ApiSettings__BaseUrl`).

## Post-course improvements

Changes made after the course to make the project safer and easier to run:

- **Secrets:** removed the database password from `appsettings.json`; the connection string now comes from user-secrets or environment variables, and the API fails fast with a clear message when it is missing.
- **Passwords:** user passwords are stored as salted PBKDF2 hashes (ASP.NET Core `PasswordHasher`) instead of plain text. The missing `Usuarios` table was added to the schema script.
- **Data integrity:** creating, updating and deleting a reservation now runs inside a SQL transaction, so a failure can't leave a reservation without its detail or a room wrongly marked as occupied.
- **Business rules:** the API returns `409 Conflict` when booking a room that isn't available, `400 Bad Request` when check-out is before check-in, and `404 Not Found` when deleting a reservation that doesn't exist. Deleting a reservation frees its room.
- **Configuration:** the web app gets the API address from configuration and uses `IHttpClientFactory` instead of a hard-coded URL and a new `HttpClient` in every controller.
- **Security:** cookie authentication protects every page; previously, pages could be opened without logging in.
- **Reports:** added the missing `GET /api/Reservacion/detalles` endpoint and removed the user table from the export list.
- **Operations:** `/health` endpoint, Docker Compose for SQL Server with automatic database setup, demo data, one solution file and a clean repository structure.

## Known limitations and next steps

- Roles are enforced at the SQL level, not yet inside the web app (every signed-in user sees every screen).
- API errors return the exception message to help debugging in a classroom setting; a production version would log it and return a generic message.
- No automated tests yet: next step is xUnit tests for the reservation rules and a GitHub Actions build.

## Project structure

```
├── database/
│   ├── 01_schema.sql         # database, logins/permissions, tables
│   └── 02_seed.sql           # demo data (admin / Admin123!)
├── docs/                     # original user manual and configuration manual (Spanish)
├── src/
│   ├── HotelAPI/             # ASP.NET Core Web API
│   └── HotelMVC/             # ASP.NET Core MVC web app
├── docker-compose.yml
└── HotelManagementSystem.sln
```

## Team

Team project by *Grupo Hotelero "Los Engasaurios"*: Erick Ernesto Saquilmer Mansilla, **David Josué Revolorio Elías**, Mario de Jesús Archila García, Erick Samuel Ronquillo González and Ricardo Antonio López Corado.

Post-course improvements and this repository: [David Revolorio](https://www.linkedin.com/in/david-revolorio-31a048259/).
