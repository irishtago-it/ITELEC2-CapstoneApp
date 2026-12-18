# Capstone App

A small Windows desktop app for keeping a list of students. Staff log in with their own account, add students to a database and export a CSV report that opens correctly in Excel.

- **Course:** ITELEC2 (C# Language), BSIT - 3.5, National Teachers College
- **Author:** Irish Nicole E. Tago (individual work)
- **Instructor:** Edward James V. Grageda
- **Version:** 1.0.1
- **Technology:** C# Windows Forms, .NET 8, SQL Server LocalDB, ClickOnce

All names, students and passwords in this project are invented practice data.

## 1. Prerequisites

| You want to | You need |
|---|---|
| Build and run from source (recommended for reviewers) | Windows 10 or 11; Visual Studio 2022 or newer with the ".NET desktop development" workload; the .NET 8 SDK; SQL Server LocalDB (installed with Visual Studio); internet once, for the NuGet restore (Microsoft.Data.SqlClient 5.2.2) |
| Install the published build | Windows 10 or 11; SQL Server LocalDB; access to the shared publish folder (see Option A). The build is self-contained, so no separate .NET install is needed. |

## 2. Installation

### Option A: install the published build (ClickOnce)

The publish folder is shared from the author's PC, so this works only on the author's network and only while that PC is on.

1. Open `\\NICOLEHP\Users\nicse\Downloads\ITELEC2publish`.
2. Double-click `setup.exe`.
3. The build is **not signed**, so Windows may show an "unknown publisher" warning. Choose to continue the installation.
4. Start **CapstoneApp** from the Start menu.

### Option B: build from source

1. Clone this repository and open `CapstoneApp.sln` in Visual Studio.
2. Wait for the NuGet packages to restore.
3. Press **F5**.

## 3. Database setup

The connection string is in `appsettings.json` and points to LocalDB:

```
Server=(localdb)\MSSQLLocalDB;Database=CapstoneDb;Integrated Security=true;...
```

It contains no password. **You do not have to run anything by hand:** on the first start the app creates the database `CapstoneDb`, the tables `Users` and `Students`, and three fictional sample students. The same statements are in `Database/CapstoneDb.sql` if you prefer to run them yourself (SQL Server Object Explorer or `sqlcmd`).

Each Windows user has their own LocalDB instance, so each user starts with a separate database.

If the app says it could not reach its database: make sure LocalDB is installed (Visual Studio Installer), wait a few seconds after the very first start, and try again. Details are written to the log (section 5).

## 4. First run and user workflows

There are **no default accounts**.

**Create an account and log in**

1. On the Login window type a username (3-50 letters, numbers, dot, dash or underscore) and a password (8-128 characters).
2. Click **Create account**, then **Log in**. A wrong user name and a wrong password give the same message.

![Login window](docs/img/login.png)
![Invalid login message](docs/img/invalid-login.png)

**Work with students**

1. The main form shows the students from the database.
2. Pick a **Course**; the app remembers your last choice.
3. Type a **Student name** (required, up to 100 characters) and click **Add student**. Names with commas or quote marks are kept in one cell.
4. Click **Export report (CSV)**, choose a folder and open the file in Excel. **About** shows the version.

![Main form](docs/img/main-form.png)

**When something goes wrong**, the app shows a friendly message and does not crash. For example, exporting to a file that is open in Excel:

![Export error](docs/img/export-error.png)

## 5. Where files are saved

Everything the app writes for the user is in `%AppData%\ITELEC2Capstone`:

| File | Content |
|---|---|
| `settings.txt` | the last course selected |
| `app.log` | one line per event: `time | level | version | message` |

![Log file](docs/img/app-log.png)

Failed logins are logged by user name only. Passwords are never logged.

## 6. Architecture

```
CapstoneApp.sln / CapstoneApp.csproj
appsettings.json            connection string (no password)
Program.cs                  starts the app: database setup, then LoginForm, then MainForm
LoginForm.cs                login and "Create account"
MainForm.cs                 student list, add student, CSV export, About
Services/
  Database.cs               reads the connection string; creates database and tables
  UserRepository.cs         create user, validate login (parameterized SQL)
  StudentRepository.cs      read and add students (parameterized SQL)
  PasswordHasher.cs         PBKDF2-SHA256 hash and check
  Logger.cs                 writes app.log
  SettingsStore.cs          saves and loads settings.txt
  CsvExporter.cs            writes the CSV report
  AppPaths.cs               the AppData folder
Database/CapstoneDb.sql     the same database script, for manual setup
```

The forms handle the screens and messages; the `Services` folder holds the SQL, hashing and file code.

## 7. Security notes

- Passwords are never stored. Each user has a random 16-byte salt and a 32-byte hash (PBKDF2-HMAC-SHA256, 600,000 iterations) in `VARBINARY` columns. Login hashes the typed password with the stored salt and compares in fixed time.
- All SQL uses parameters.
- No passwords, test accounts or connection passwords are in the source or the SQL script.
- Search of the solution for `password=`, `pwd=` and `admin` found 0 matches.

## 8. Testing

Test results with screenshots are in the Week 7-8 verification worksheet (17 tests, including a regression run on version 1.0.1) and the Week 6 output document.

## 9. Known limitations

- No lock-out after many failed logins.
- Anyone can create an account from the login form.
- `app.log` grows without limit.
- The build is unsigned, so Windows warns about the publisher.
- SQL Server LocalDB is needed on every computer, and each Windows user has their own data.
- The ClickOnce share is on the author's PC.
- The automatic update check at start-up was not tested; updates were applied manually.
- Users cannot roll back from Windows Settings.
- The `CreatedAt` column shows UTC time.
- There is no password reset.

## 10. Maintenance

- **Version:** change *Package version* in Project Properties > Package > General. The version appears on the main form, in About and in every log line.
- **Publish:** build in Release, then Publish > ClickOnce (self-contained, win-x64). Installed apps update from the publish folder.
- **Go back:** republish the last good code as a higher version and restore the database backup taken before the release.
- **Support:** ask for the version number, the steps, what was expected, what happened and the last lines of `app.log`.
