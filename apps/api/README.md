# HelpingHand API (.NET 9)

Backend for the HelpingHand lending app. Uses PostgreSQL.

## Environments

Set `ASPNETCORE_ENVIRONMENT` to one of: `Development`, `Staging`, `Production`.  
The matching `appsettings.{Environment}.json` is loaded (plus base `appsettings.json`).

- **Development:** `appsettings.Development.json` – local DB (e.g. `HelpingHand_Dev`)
- **Staging:** `appsettings.Staging.json` – staging DB and CORS
- **Production:** `appsettings.Production.json` – production DB and CORS

## Create the database (PostgreSQL)

With PostgreSQL installed and running:

```bash
# Using psql (replace user/password if needed)
psql -U postgres -c "CREATE DATABASE \"HelpingHand_Dev\";"
```

Then update the connection string in `appsettings.Development.json` if your username/password differ.

## Run

```bash
cd apps/api
dotnet run
```

Runs with `Development` by default (see `Properties/launchSettings.json`). For staging/prod, set the environment or use the matching launch profile.

## Migrations (when you add entities)

```bash
dotnet ef migrations add InitialCreate --project apps/api
dotnet ef database update --project apps/api
```

Install the EF CLI if needed: `dotnet tool install --global dotnet-ef`
