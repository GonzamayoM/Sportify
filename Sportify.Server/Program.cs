using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<SportifyDB>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<Sportify.Server.Repository.UsuarioRepo>();

builder.Services.AddScoped<Sportify.Server.Repository.ClassRepo>();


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
// Cambia tu AddControllers por este:
builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Esto le da a C# el superpoder de entender Enums en formato de texto ("Lunes", "Yoga", etc.)
    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

// Comienza a construir CORTE minecraft
var app = builder.Build();


app.UseRouting();

// Redirige el http -> https
app.UseHttpsRedirection();

// Para la autentiicacion
app.UseAuthorization();

// Habilita los controllers
app.MapControllers();

app.UseCors("EnableReact");

// Si no encuentra un endpoint, es redirigido a esta pagina, ver a futuro
app.MapFallbackToFile("/index.html");

app.Run();



