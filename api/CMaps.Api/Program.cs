using System.Text.Json.Serialization;
using CMaps.Data;
using CMaps.Data.Serveis;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Base de dades i serveis
// Sense opcions: la configuració és a CMapsContext.OnConfiguring
builder.Services.AddDbContext<CMapsContext>();
builder.Services.AddScoped<LlocService>();
builder.Services.AddScoped<RessenyaService>();
builder.Services.AddScoped<ZonaService>();
builder.Services.AddScoped<UsuariService>();

// 2. Controladors + JSON
builder.Services.AddControllers(o => o.ModelMetadataDetailsProviders
        .Add(new SystemTextJsonValidationMetadataProvider()))
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters
        .Add(new JsonStringEnumConverter()));

// 3. CORS: deixa que el frontend (port 5173) cridi l'API
builder.Services.AddCors(o => o.AddPolicy("frontend", p => p
    .WithOrigins("http://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));

// 4. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 5. Crear la BD si no existeix
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<CMapsContext>();
    bool creada = ctx.Database.EnsureCreated();   // BD + seed si no existeix

    // Variant A: l'índex espacial, només si s'acaba de crear
    if (creada)
    {
        ctx.Database.ExecuteSqlRaw(
            "CREATE SPATIAL INDEX IX_Llocs_Ubicacio ON Llocs(Ubicacio)");
    }
}

// 6. Middleware
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("frontend");
app.MapControllers();
app.Run();