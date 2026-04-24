# Example .NET 7.0 ASP.NET Core API

> ⚠️ **This repo contains intentional vulnerabilities and fake secrets for security scanner testing. DO NOT use in production.**

## Stack
- **Framework:** ASP.NET Core 7.0
- **Language:** C# 11
- **Build:** dotnet CLI
- **Note:** .NET 7.0 is EOL (ended May 14, 2024)

## Endpoints
| Method | Path | Response |
|--------|------|----------|
| GET | `/` | `{"message":"hello","framework":"ASP.NET Core","version":"7.0","dotnet":".NET 7.0","greeting":"hi"}` |
| GET | `/health` | `{"status":"UP"}` |

## Run
```bash
dotnet run
```

## Docker
```bash
docker build -t example-dotnet-7.0 .
docker run -p 8080:8080 example-dotnet-7.0
```

## Intentional Vulnerabilities
- .NET 7.0 runtime (EOL — no more security patches)
- Newtonsoft.Json 11.0.2 (CVEs)
- System.Text.RegularExpressions 4.3.0 (ReDoS CVEs)
- Microsoft.Data.SqlClient 4.0.0 (CVEs)
- System.Drawing.Common 5.0.0 (CVEs)
- System.Net.Http 4.3.0 (CVEs)

## Intentional Secrets
- SQL Server connection string with password
- GitHub PAT
- Heroku API key
- DigitalOcean token
- PagerDuty API key
