using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Quartz;
using Sportify.Server.Job;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<SportifyDB>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<Sportify.Server.Repository.UsuarioRepo>();

builder.Services.AddScoped<Sportify.Server.Repository.ClassRepo>();
builder.Services.AddScoped<Sportify.Server.Service.ServicioMensual>();
builder.Services.AddScoped<Sportify.Server.Service.EmailService>();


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
builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey("TareaMensual");
    
    // Registramos el Job
    q.AddJob<TareaMensualJob>(opts => opts.WithIdentity(jobKey));
    
    // Creamos el Trigger para que se ejecute el día 1 de cada mes a las 00:00:00
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("TareaMensual-trigger")
        .WithCronSchedule("0 0 0 1 * ?")); 
});

// Agregamos Quartz como un servicio en segundo plano
builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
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



