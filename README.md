# User Manager

A Windows desktop application built with WPF and .NET 8 for managing user accounts. Supports login, role-based access (Admin / User), and full CRUD operations on users.

---

## Prerequisites

- Windows 10 or Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8) — if not installed, run:

```powershell
winget install Microsoft.DotNet.SDK.8 --source winget
```

---

## Project Structure

```
UserManager/
├── Converters/
│   └── StringToVisibilityConverter.cs
├── Data/
│   └── DatabaseService.cs        # SQLite database access
├── Models/
│   └── User.cs                   # User entity
├── ViewModels/
│   ├── LoginViewModel.cs
│   ├── RelayCommand.cs
│   ├── UsersViewModel.cs
│   └── ViewModelBase.cs
├── Views/
│   ├── LoginWindow.xaml           # Login screen
│   ├── MainWindow.xaml            # User management dashboard
│   └── UserDialog.xaml            # Add / Edit user form
├── App.xaml                       # Global styles and resources
└── UserManager.csproj
```

---

## First-Time Setup

1. **Clone or download** this project to your machine.

2. **Open a terminal** (PowerShell or Command Prompt) and navigate to the project folder:

```powershell
cd path\to\windows_app\UserManager
```

3. **Restore dependencies** (NuGet packages are downloaded automatically):

```powershell
dotnet restore
```

---

## Running the App

```powershell
dotnet run
```

On the first run, the app will automatically:
- Create a local SQLite database at `%LOCALAPPDATA%\UserManager\users.db`
- Seed a default admin account

---

## Default Admin Credentials

| Field    | Value      |
|----------|------------|
| Username | `admin`    |
| Password | `Admin123!` |

> Change the admin password after first login via the Edit user dialog.

---

## Building a Release Executable

To produce a standalone `.exe`:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true
```

The output will be in:

```
bin\Release\net8.0-windows\win-x64\publish\UserManager.exe
```

---

## Features

- Secure login with BCrypt-hashed passwords
- View all users in a sortable table
- Add new users with full name, username, email, role, and password
- Edit existing users (leave password blank to keep the current one)
- Delete users (the built-in `admin` account cannot be deleted)
- Role assignment: `Admin` or `User`

---

## Dependencies

| Package | Purpose |
|---|---|
| `Microsoft.Data.Sqlite` | Local SQLite database |
| `BCrypt.Net-Next` | Password hashing |
