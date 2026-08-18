using Microsoft.EntityFrameworkCore;
using ProgramacionV.Api.Data;
using ProgramacionV.Api.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configura SQLite.
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"));
});

// Registra los repositorios.
builder.Services.AddScoped<ProgramaRepository>();
builder.Services.AddScoped<EstudianteRepository>();


var app = builder.Build();

// Configure the HTTP request pipeline.
 app.MapOpenApi();

// Habilita Scalar.
app.MapScalarApiReference(options =>
{
    options.WithTitle(
        "Programación V - API Gestión Académica");
});

// Cuando se ingresa a la raíz,
// redirige automáticamente hacia Scalar.
app.MapGet("/", () =>
    Results.Redirect("/scalar/v1"));

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
