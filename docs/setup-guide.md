# Setup Guide

1. Install .NET SDK 8 and Docker.
2. Update `appsettings.Production.json` secrets via environment variables / Azure Key Vault.
3. Run SQL Server using Docker compose.
4. Restore and build:
   - `dotnet restore`
   - `dotnet build`
5. Run migrations:
   - `dotnet ef database update --project src/IKart.Infrastructure --startup-project src/IKart.Presentation`
6. Seed roles:
   - Admin, User.
7. Run app:
   - `dotnet run --project src/IKart.Presentation`
8. Execute tests:
   - `dotnet test`

## Production hardening
- Enable HSTS and strict cookie policies.
- Rotate encryption/JWT keys.
- Configure WAF + DDoS rules.
- Turn on centralized SIEM logging.
