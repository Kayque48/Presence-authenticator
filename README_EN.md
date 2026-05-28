> [Versão em português](README.md)

# Promoter Access Control

Academic system for managing promoter access and duration at company locations, developed as a Capstone/TCC project in Systems Analysis and Development.

The project demonstrates integration between a web frontend, an ASP.NET Core REST API, a MySQL relational database, JWT authentication, reports, CSV export, dashboard charts, and automated tests.

## Objective

Centralize promoter access control, supporting:

- company and promoter registration;
- links between promoters and companies;
- distinction between shared and exclusive promoters;
- entry and exit registration;
- reconstruction of active attendances after backend restart;
- duration calculation;
- dashboard, history, and report views;
- CSV export for external analysis.

## Technology Stack

| Layer | Technology |
| --- | --- |
| Backend | ASP.NET Core (C#) |
| Database | MySQL with official SQL script |
| Frontend | HTML5, CSS3, and vanilla JavaScript |
| Authentication | JWT Bearer Token |
| ORM | Entity Framework Core |
| Password security | BCrypt |
| Tests | xUnit |

## Project Structure

```text
PromoterAccessControl/
├── backend/
│   ├── ControlePromotores.Api/
│   │   ├── Controllers/
│   │   ├── Services/
│   │   ├── Models/
│   │   ├── DTOs/
│   │   ├── BD/
│   │   ├── Data/
│   │   └── Utils/
│   └── ControlePromotores.Api.Tests/
├── frontend/
│   ├── css/
│   ├── img/
│   ├── js/
│   └── *.html
├── database/
│   └── PromoterAccessControlDB.sql
└── docs/
```

The `database/PromoterAccessControlDB.sql` file is the official MySQL database base. Entity Framework migrations were evaluated and left as a future improvement, not as the official source for this version.

## Implemented Features

### Authentication

- Login with username and password.
- JWT generation and validation.
- Role-based access control.
- Passwords stored with BCrypt hashes.

### Companies And Promoters

- Company CRUD.
- Promoter CRUD.
- CPF, CNPJ, email, and link validations.
- Support for shared and exclusive promoters.
- Allowed-day control for entry registration.

### Time Tracking

- Entry validated by link, active company, active promoter, and allowed day.
- Exit does not validate the allowed day, so an already open attendance can always be closed.
- Active attendance identified by an entry without a later exit for the same promoter and company.
- Active promoter list rebuilt from the database when the screen is opened or reloaded.
- Dates are stored in UTC in the database.
- Times are displayed in local time in the interface, reports, and exports.

### Dashboard, Reports And Export

- Dashboard with indicators and charts.
- Reports by date range, company, and promoter.
- History with entry, exit, duration, and allowed-day status.
- CSV export with entry, exit, and duration.
- CSV filename includes date range and filters when applicable.

## How To Run

### Prerequisites

- .NET SDK compatible with the project.
- MySQL Server.
- Local HTTP server for the frontend, such as Live Server, `http-server`, or `python -m http.server`.

### Database

Run the official SQL script in MySQL:

```bash
mysql -u root -p < database/PromoterAccessControlDB.sql
```

Configure local settings in `backend/ControlePromotores.Api/appsettings.Development.json`. This file is local and should not commit real secrets:

```json
{
  "UseSqlite": false,
  "ConnectionStrings": {
    "MySqlConnection": "Server=localhost;Port=3306;Database=promoter_checkin;User Id=root;Password=your_password;"
  },
  "Jwt": {
    "Key": "your-secret-key-minimum-32-characters",
    "Issuer": "ControlePromotoresAPI",
    "Audience": "ControlePromotoresClient",
    "ExpirationMinutes": 1440
  }
}
```

### Backend

```bash
cd backend/ControlePromotores.Api
dotnet restore
dotnet run
```

Common local endpoints:

- HTTP API: `http://localhost:5297`
- Swagger: `http://localhost:5297/swagger`

### Frontend

```bash
cd frontend
python -m http.server 8000
```

Then open `http://localhost:8000`.

## Tests And Build

Final branch validation:

- `dotnet test` passed with 14 tests.
- `dotnet build` passed with 0 warnings and 0 errors.
- Ultimate Demo passed in the main flow.

Recommended commands:

```bash
dotnet test backend/ControlePromotores.Api.Tests/ControlePromotores.Api.Tests.csproj --no-restore
dotnet build backend/ControlePromotores.Api/ControlePromotores.Api.sln --no-restore
```

The automated tests use xUnit and cover core rules for companies, allowed days, entry/exit registration, restored attendance, and reports.

## Validated Main Flow

1. Login.
2. Company registration.
3. Promoter registration.
4. Link promoter to company.
5. Entry registration.
6. Active promoter view.
7. Backend restart while keeping active attendance.
8. Exit registration.
9. Dashboard with charts.
10. History and report views.
11. CSV export.

## Final Status

Technically ready for presentation and merge, with code frozen except for critical bugs.

Implemented and validated:

- ASP.NET Core with layered architecture.
- MySQL using the official SQL script.
- HTML/CSS/JS frontend.
- JWT and BCrypt.
- Dashboard with charts.
- Reports and CSV.
- Shared/exclusive promoter rules.
- UTC time in the database and local time in the interface.
- xUnit test suite with 14 passing tests.

Future improvements:

- formal adoption of migrations;
- CI pipeline;
- browser E2E tests;
- professional secret management;
- CORS review and production hardening;
- structural refactors outside the TCC scope.

## Security And LGPD

The project includes JWT authentication, BCrypt password hashing, and input validation. As a Capstone/TCC project, it should not be presented as a corporate LGPD-compliant solution.

Personal data handled:

- name;
- CPF;
- phone number;
- email;
- company link;
- entry and exit records.

In production, formal data retention, stricter export control, consistent masking, secret management, and access governance would be required.

## Additional Documentation

- [Overview](docs/visao-geral.md) (Portuguese)
- [Architecture](docs/arquitetura.md) (Portuguese)
- [Functional Flow](docs/fluxo-funcional.md) (Portuguese)
- [Technical Decisions](docs/decisoes-tecnicas.md) (Portuguese)
- [Retest Manual](docs/manual-de-reteste.md) (Portuguese)
- [Presentation Guide](docs/roteiro-de-apresentacao.md) (Portuguese)
- [Security and LGPD](docs/seguranca-e-lgpd.md) (Portuguese)
- [Technical Pending Items](docs/pendencias-tecnicas.md) (Portuguese)

## Team

- Camila: backend development
- Kayque: database
- Mateus: frontend development

Capstone/TCC project in Systems Analysis and Development.
