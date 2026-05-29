using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Sportify.Server.Repositories;
using Sportify.Server.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));

builder.Services.AddDbContext<SportifyDB>(options =>
    options.UseMySql(connectionString, serverVersion));

builder.Services.AddScoped<PagarRestoRepo>();
builder.Services.AddScoped<PagarSeñaRepo>();
builder.Services.AddScoped<PagarConTarjetaRepo>();
builder.Services.AddScoped<PagarRestoPaymentService>();

builder.Services.AddHttpClient();


builder.Services.AddCors(options =>
{
    options.AddPolicy("EnableReact", app =>
    {
        app.WithOrigins("http://localhost:3000", "https://localhost:50199") // Puertos del front
           .AllowAnyHeader()
           .AllowAnyMethod();
    });
});

// Añade los controladores
builder.Services.AddControllers();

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



