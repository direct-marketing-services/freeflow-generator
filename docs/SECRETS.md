# Secrets and Configuration

This document lists the secrets and environment-specific configuration required to run the application. No real values are committed to the repository.

## Required User Secrets (DMS.Api)

Configure these via `dotnet user-secrets --project src/DMS.Api/DMS.Api.csproj set <key> <value>`:

- `ConnectionStrings:DmsDb` — SQL Server connection string for the DMS database.

## Required Environment / appsettings.Development.json

Create `src/DMS.Api/appsettings.Development.json` locally (it is gitignored) with real values for:

- `Printing:PrinterHost` — hostname or IP of the LPR printer.
- `Printing:OutputDirectory` — directory whitelist for printable files.
- `Printing:QueueMap` — map of logical queue keys to actual printer queue names.

Example:

```json
{
  "Printing": {
    "PrinterHost": "printer.example.local",
    "OutputDirectory": "/var/dms/outputs",
    "QueueMap": {
      "default": "VIPP",
      "invoice_hu": "VIPP_INVOICE_HU",
      "double_invoice_hu": "VIPP_DOUBLE_INVOICE_HU"
    }
  }
}
```

## Do Not Commit

Never commit files containing:

- SQL passwords
- Printer IP addresses or hostnames
- Real queue names if they are considered sensitive
- Private keys or tokens

Use `dotnet user-secrets` for connection strings and `appsettings.Development.json` for local printer configuration.
