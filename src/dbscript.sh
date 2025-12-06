export ASPNETCORE_ENVIRONMENT=Database
dotnet ef database drop
dotnet ef migrations remove
dotnet ef migrations add InitialMigration --project ./SistemNotaris.Api.csproj
dotnet ef database update