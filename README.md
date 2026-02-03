# UserManagementApp

A simple .NET 8 web application that provides login and user management (CRUD) with SQLite storage.

## Features
- Login for active users only
- User management: create, list, update, delete
- Session-based authentication
- SQLite database

## Prerequisites
- .NET 8 SDK

## Run locally
```bash
cd UserManagementApp

dotnet restore

dotnet run
```

The app will create `usermanagement.db` on first run.

## Default user
- Username: `admin`
- Password: `Admin@123`

## Notes
- Passwords are stored in plain text (as required for the task).
