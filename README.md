# Clean Architecture Template

This folder contains a reusable `dotnet new` template with:

- `EnterpriseDDD.Api`
- `EnterpriseDDD.Application`
- `EnterpriseDDD.Domain`
- `EnterpriseDDD.Infrastructure`

The generated project starts with cross-cutting infrastructure already wired:

- `AppUser` with ASP.NET Core Identity
- JWT authentication and refresh tokens
- soft delete for users
- current-user service
- global exception handling middleware
- request correlation middleware
- SMTP notification service
- Paymob checkout service
- Paymob webhook parser endpoint
- SQLite persistence so the template runs immediately

It does not include domain modules like `Room` or `Booking`.

## Install locally

```bash
dotnet new install ./ProjectTemplate
```

## Create a new project

```bash
dotnet new clean-arch-api -n MyProject
```

## Notes

- `EnterpriseDDD` is replaced automatically with the name passed to `dotnet new`.
- The template uses placeholder values in `appsettings.json`. Replace JWT, SMTP, and Paymob configuration before production use.
- Startup uses `EnsureCreatedAsync()` for a fast first run. Switch to EF Core migrations when you are ready.
