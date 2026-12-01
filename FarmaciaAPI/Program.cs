using FarmaciaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FarmaciaDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("FarmaciaMAUI")
        ?? throw new InvalidOperationException(
            "Falta la cadena de conexión 'ConnectionStrings:FarmaciaMAUI'. " +
            "Configúrala con dotnet user-secrets o variables de entorno.")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Solo para desarrollo: permite probar la API desde herramientas web/Heroku locales.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Development", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.UseCors("Development");
}
else
{
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor",
                Detail = "Ocurrió un error inesperado. Revisa los logs de la API."
            });
        });
    });
}

// La app MAUI se conecta por HTTP; HTTPS se gestiona en el reverse proxy cuando aplique.
app.MapControllers();

app.Run();
