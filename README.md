for database run on package manager console

dotnet ef migrations add InitialCreate
dotnet ef database update


"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HRMSDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
}
