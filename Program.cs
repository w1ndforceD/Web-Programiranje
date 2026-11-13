var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi(); //registruje OpenApi (Swagger)

//Govorimo app da koristimo kontrolere
builder.Services.AddControllers().AddXmlDataContractSerializerFormatters();

//povezujemo StudentContext.cs sa SqLite bazom preko connection stringa
builder.Services.AddDbContext<StudentContext> 
(options =>{
    options.UseSqlite(builder.Configuration.GetConnectionString("StudentCS"));
});


var app = builder.Build();

//Pipline podasavanja
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// mapiramo rude iz nasih kontrolera
app.MapControllers();

app.Run();