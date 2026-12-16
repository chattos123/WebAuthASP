*Sqlite*
*Remove Migration*
Remove-Item -Recurse -Force Migrations
*Perform Migration*
dotnet ef migrations add InitialCreate --context SqliteAppDbContext -o Migrations/Sqlite
dotnet ef database update --context SqliteAppDbContext
*SqlServer*
dotnet ef migrations add InitialCreate --context SqlServerAppDbContext -o Migrations/SqlServer
dotnet ef database update --context SqlServerAppDbContext
