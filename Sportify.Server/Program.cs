using Microsoft.EntityFrameworkCore;
using Sportify.Server.Context;
using Sportify.Server.Models;
using Sportify.Server.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<SportifyDB>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddIdentity<Sportify.Server.Models.Usuario, Microsoft.AspNetCore.Identity.IdentityRole<int>>(options =>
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

// 1. UNIFICAMOS CORS: Ponemos todas tus URLs posibles (con HTTP y HTTPS)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins(
                "http://localhost:50199", 
                "https://localhost:50199", // El de tu captura actual
                "http://localhost:5173",  // Por si volvés a usar Vite común
                "http://localhost:3000"
              ) 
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

builder.Services.AddScoped<Sportify.Server.Services.EmailService>();

// Añade los controladores
builder.Services.AddControllers();

var app = builder.Build();


// 1. SIEMPRE PRIMERO: Ataja el Preflight del navegador y le clava las cabeceras CORS
app.UseCors("AllowReactApp"); 

// 2. Redirección y archivos estáticos
app.UseHttpsRedirection();
app.UseStaticFiles();

// 3. Enrutamiento
app.UseRouting();

// 4. Seguridad (Primero quién sos, después qué podés hacer)
app.UseAuthentication();
app.UseAuthorization();

// 5. Mapeo de endpoints finales
app.MapControllers();
app.MapFallbackToFile("/index.html");

app.Run();