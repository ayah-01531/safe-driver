# SafeDrive - FR-26 Dashboard Charts

## Overview

Standalone Angular frontend for FR-26 (Issue #18).

Features:
- Fleet average score line chart for the last 8 weeks.
- Driving events by type bar chart for the last 30 days.
- Real data from the SafeDrive backend API.
- Admin and SafetyManager access.
- Login, logout, data refresh and error handling.

## Requirements

- Node.js 24
- npm 11
- Angular 21
- .NET 10 SDK
- Configured PostgreSQL database

## Run the Backend

From the repository root:

```powershell
dotnet run --project .\BackEnd\DalilAcademy.API\SafeDrive.API.csproj --urls http://localhost:5087
```

## Run the Frontend

Open a separate terminal from the repository root:

```powershell
cd .\FR26-Frontend
npm ci
npm start -- --proxy-config proxy.conf.json --port 4200
```

Open http://localhost:4200

Sign in using an existing Admin or SafetyManager account.

## API Integration

- POST /api/Auth/login
- GET /api/Dashboard/charts

The development proxy forwards API requests to localhost:5087.

## Chart Behavior

- Eight calendar weeks starting on Sunday, using UTC.
- Missing weekly scores are displayed as gaps.
- Events are counted over the last 30 days.
- Event types with no records are displayed as zero.

## Verification

- Production build: Passed.
- Admin access: Passed.
- SafetyManager access: Passed.
- Driver access restriction: Passed.
- Invalid credentials: Passed.
- Chart data verification: Passed.
- Data refresh and logout: Passed.

## Notes

This frontend is isolated from the team's existing frontend
to allow independent review and future integration.

Authentication tokens are stored in memory.
Reloading the browser requires signing in again.

The development proxy is not a production deployment configuration.

Automated frontend tests have not been implemented.

Production dependency audit reported zero vulnerabilities.
The full dependency audit reported 16 moderate vulnerabilities
in development dependencies. A forced Angular CLI upgrade was
avoided to maintain compatibility with Angular 21.