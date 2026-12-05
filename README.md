# GymManagement

Skeleton for a .NET 9 WinForms Gym Management System.

## Quick start

1. Run `SQL/00_Database_And_Tables.sql`, then `SQL/01_Seed_Data.sql`, then `SQL/02_Auth_SPs.sql` through `SQL/09_Dashboard_SPs.sql` in SQL Server Management Studio or `sqlcmd`.
2. Edit the connection string in `GymManagement/appsettings.json`.
3. Run `dotnet restore` and `dotnet build GymManagement.sln`.
4. Run `dotnet run --project GymManagement/GymManagement.csproj`.

The seeded login is `admin` / `admin123`. All C# database access is intentionally routed through stored procedures via `DAL/DbHelper.cs`. Business logic is left as TODO work for the team; see `TASKS.md`.
