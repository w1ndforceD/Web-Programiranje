var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<IspitContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("IspitCS"));
});

builder.Services.AddCors(options =>
{
    // Proveriti port!
    options.AddPolicy("CORS", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .WithOrigins("http://localhost:5500",
                           "https://localhost:5500",
                           "http://127.0.0.1:5500",
                           "https://127.0.0.1:5500");
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

if (args.Contains("http", StringComparer.OrdinalIgnoreCase))
{
    string fileName = await app.GenerateRequestsHttpFileAsync();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Generated HTTP file: {fileName} successfully.");
    Console.ResetColor();
    return;
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
}

app.UseCors("CORS");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
