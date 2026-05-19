using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Sportify.Server.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<SportifyDB>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));


builder.Services.AddCors(options =>
{
    options.AddPolicy("EnableReact", app =>
    {
        app.WithOrigins("https://localhost:50199") // Puertos del front
           .AllowAnyHeader()
           .AllowAnyMethod();
    });
});

// Añade los controladores
builder.Services.AddControllers();

builder.Services.AddScoped<ClaseRepo>();
builder.Services.AddScoped<ListaEsperaRepo>();

// Comienza a construir CORTE minecraft
var app = builder.Build();

app.UseRouting();

app.UseCors("EnableReact");

// Redirige el http -> https
app.UseHttpsRedirection();

// Para la autentiicacion
app.UseAuthorization();

// Habilita los controllers
app.MapControllers();

// Si no encuentra un endpoint, es redirigido a esta pagina, ver a futuro
app.MapFallbackToFile("/index.html");

app.Run();



