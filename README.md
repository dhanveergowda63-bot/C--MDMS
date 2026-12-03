# MDMS — Phase 1 frontend foundation
.NET 10. Run from this directory in PowerShell.

```powershell
dotnet build MDMS.slnx
dotnet run --project Frontend/MDMS.Web --urls http://localhost:5273
```
Open http://localhost:5273/login and select a workspace. No authentication or database is needed to navigate. Data-dependent screens show unavailable/empty states until API integration.

Optional second terminal: `dotnet run --project Backend/MDMS.API --urls http://localhost:5272` (health endpoint only: `/api/health`). The API skeleton is not the completed backend.

## Structure
Role page definitions are split in Services/Pages. Role view entry points live in Views/EndUser, Zone and Enterprise; reusable views are in Views/Shared. PortalController handles preview routes; MdmsApiClient owns HTTP. CSS tokens, shell, components, pages and redesign styles are separate. JavaScript handles local interactions. Backend projects follow the guide's dependency direction.

## Next checkpoint
Define Domain entities, Application DTOs/query interfaces, Infrastructure EF Core repositories, PostgreSQL Docker configuration, migrations and repeatable seeds. Then implement GET endpoints and replace generic JSON page mapping with typed feature DTOs. Charts and dashboard values remain placeholders; complete data-bound charts, settings validation, filters and detail tabs in integration. No fake seed records, no database writes, no real authentication.

## Verification
Build and runtime checks must be performed locally; .NET SDK was unavailable in the generation environment.
