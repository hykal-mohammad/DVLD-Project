# DVLD – Driving & Vehicle License Department System

A desktop application that manages the workflow of a driving and vehicle licensing department: applications, test appointments, license issuing and renewal.

**Tech stack:** C# · .NET Framework 4.8 · WinForms · SQL Server (T-SQL)

> **Status:** In active development. Currently hardening the project for security and testability (see [Roadmap](#roadmap)).

---

## Screenshots

### Login
![Login window](docs/login.png)

### Main window
![Main window](docs/main.png)

---

## Features

- User login and management (add, edit, change password)
- People management (add, edit, search, view details)
- Local driving license applications
- Vision, written and street test scheduling
- License issuing, renewal, and replacement for lost or damaged licenses
- International licenses
- Drivers list and license history
- Application type and test type management

---

## Architecture

The solution is split into three layers:

`DVLD_UI → DVLD_Business → DVLD_DataAccess`

- **DVLD_UI** (WinForms): displays data and collects user input. References only the Business layer. It can be replaced (for example with WPF) without changing the layers below it.
- **DVLD_Business**: domain classes and workflow rules. References only the Data Access layer.
- **DVLD_DataAccess**: the only layer that connects to SQL Server. Knows nothing about the layers above it.

**Why layers:** each one has a clear responsibility, which makes bugs easier to locate and changes easier to make. The UI never talks to the database directly.

```
DVLD/
├── DVLD_UI/           # WinForms presentation layer
├── DVLD_Business/     # Business layer
├── DVLD_DataAccess/   # Data access layer
├── database/          # SQL script to create the database
└── DVLD.sln
```

---

## Security

- **SQL injection prevention:** database queries are parameterized.
- **No hardcoded credentials:** the connection string lives in `App.config` and uses Windows authentication.
- **Passwords:** currently stored in plain text (demo data only). Hashing is planned.

---

## Getting Started

### Prerequisites

- Visual Studio 2022 or later (with .NET desktop development)
- .NET Framework 4.8
- SQL Server 2025 Developer Edition and SQL Server Management Studio

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/hykal-mohammad/DVLD-Project.git
   ```

2. Create an empty database named `DVLD`, then run `database/DVLD.sql`.
3. If your SQL Server isn't the local default instance, edit the connection string in `DVLD_UI/App.config`.
4. Open `DVLD.sln`, build and run.

### Demo login

- Username: `Msaqer77`
- Password: `1234`

---

## Database

Main tables: People, Users, Applications, LocalDrivingLicenseApplications, TestAppointments, Tests, LicenseClasses, Licenses, Drivers, InternationalLicenses, DetainedLicenses.

---

## Roadmap

- [x] Three-layer structure (Presentation / Business / Data Access)
- [x] Parameterized queries in the data layer
- [x] Remove hardcoded database credentials
- [ ] Hashed password storage
- [ ] Decouple business logic from UI event handlers
- [ ] Unit tests

---

## Author

**Mohammad Hykal** · [GitHub](https://github.com/hykal-mohammad) · hykalmohammad7@gmail.com
