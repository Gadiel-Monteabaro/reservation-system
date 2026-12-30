using System.Text.Json;
using System.Text.Json.Serialization;
using Esquiu3.Api.Data;
using Esquiu3.Api.Models;
using Esquiu3.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// service add identity
builder.Services.AddIdentity<Usuario, Rol>(o =>
{
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 8;            // tu min_length=8, sin más reglas
    o.Password.RequireDigit = false;
    o.Password.RequireUppercase = false;
    o.Password.RequireLowercase = false;
    o.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Para una API: devolver 401/403 en vez de redirigir a una página de login
builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.ExpireTimeSpan = TimeSpan.FromDays(14);
    o.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = 403; return Task.CompletedTask; };
});

builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    o.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower));
});

builder.Services.Configure<ApiBehaviorOptions>(o =>
    o.InvalidModelStateResponseFactory = ctx => new BadRequestObjectResult(
        ctx.ModelState.Where(e => e.Value!.Errors.Count > 0).ToDictionary(
            e => JsonNamingPolicy.SnakeCaseLower.ConvertName(e.Key.TrimStart('$', '.')),
            e => e.Value!.Errors.Select(x => x.ErrorMessage).ToArray())));

builder.Services.AddHostedService<FinalizarReservasService>();


builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:4200")
     .AllowAnyHeader()
     .AllowAnyMethod()
     .AllowCredentials()));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(a => a.Run(async ctx =>
    {
        ctx.Response.StatusCode = 500;
        await ctx.Response.WriteAsJsonAsync(new { error = "Error interno del servidor" });
    }));
}

if (args.Contains("--seed"))
{
    await DbSeeder.SeedAsync(app.Services);
    Console.WriteLine("Test data loaded successfully");
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();