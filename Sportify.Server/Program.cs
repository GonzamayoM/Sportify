using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Sportify.Server.Repositories;
using Sportify.Server.Services;
using Quartz;
using Sportify.Server.Job;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));

builder.Services.AddDbContext<SportifyDB>(options =>
    options.UseMySql(connectionString, serverVersion));

builder.Services.AddHttpClient();

builder.Services.AddIdentity<Sportify.Server.Models.Usuario, IdentityRole<int>>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredUniqueChars = 0;
})
    .AddEntityFrameworkStores<SportifyDB>()
    .AddDefaultTokenProviders();

builder.Services.AddCors(options =>
{
    options.AddPolicy("EnableReact", policy =>
    {
        policy.WithOrigins("https://localhost:50199","https://localhost:5173") // Puertos del front
           .AllowAnyHeader()
           .AllowAnyMethod();
    });
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        ValidAudience = builder.Configuration["JWT:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"])
        )
    };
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


builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Esto le da a C# el superpoder de entender Enums en formato de texto ("Lunes", "Yoga", etc.)
    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

builder.Services.AddScoped<ClaseRepo>();
builder.Services.AddScoped<TurnoRepo>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<UsuarioRepo>();
builder.Services.AddScoped<ServicioMensual>();
builder.Services.AddScoped<AnotadosRepo>();
builder.Services.AddScoped<PagarRestoRepo>();
builder.Services.AddScoped<PagarSeniaRepo>();
builder.Services.AddScoped<PagarConTarjetaRepo>();
builder.Services.AddScoped<PagarRestoPaymentService>();
builder.Services.AddScoped<PagarCompletoService>();
builder.Services.AddScoped<ClaseHistorialJob>();
builder.Services.AddScoped<AvanzarListaService>();
builder.Services.AddScoped<AcreditadosRepo>();
builder.Services.AddScoped<MembresiaService>();
builder.Services.AddScoped<UsuariosXClaseRepo>();

// Comienza a construir CORTE minecraft
var app = builder.Build();

app.UseRouting();

app.UseCors("EnableReact");

app.UseStaticFiles();

// 4. Seguridad (Primero quién sos, después qué podés hacer)
app.UseAuthentication();
// En desarrollo evitamos forzar redirect a HTTPS para no romper ngrok/webhooks
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Para la autentiicacion
app.UseAuthorization();

// 5. Mapeo de endpoints finales
app.MapControllers();

// Si no encuentra un endpoint, es redirigido a esta pagina, ver a futuro
app.MapFallbackToFile("/index.html");

app.Run();