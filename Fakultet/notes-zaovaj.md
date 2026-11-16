[1]dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.15
[1]dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.15

- Zajebo sam u DbContext nisam dodao DbContextOptions options u onaj konstruktor
- zajebo sam i ovo:
```JSON
"ConnectionStrings": {
    "PredmetCS": "DataSource=Fakultet.db" datasource sam zajebo
  }
```

- Zajebo sam i ovo
```C#
builder.Services.AddDbContext<FakultetContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("FakultetCS"));
});

builder.Services.AddControllers().AddXmlDataContractSerializerFormatters();// ovo sam se kao setio
```

[] PredmetController.cs
[1] FakultetContext.cs
[1] Predmet.cs
[1] appsettings.json
[1] lauchSettings.json
[] Fakultet.http
[1] Implicit.cs
[1] Program.cs