var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers().AddXmlDataContractSerializerFormatters();

builder.Services.AddDbContext<DbbContext> 
  (options =>{
      options.UseSqlite(builder.Configuration.GetConnectionString("KolokvijumCS"));
      //Povezuje se na SQLite koristeci connection string iz appsettings.json-a "StudentiCS"
  });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
