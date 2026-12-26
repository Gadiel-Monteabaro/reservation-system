using System.Text.Json;
using System.Text.Json.Serialization;
using Esquiu3.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddControllers().AddJsonOptions(o =>
{
    // Igual qe DRF: nombres en snake_case y estados en minúscula
    o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    o.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower));
});

var app = builder.Build();

if (args.Contains("--seed"))
{
    await DbSeeder.SeedAsync(app.Services);
    Console.WriteLine("Test data loaded successfully");
}


app.MapControllers();

app.Run();