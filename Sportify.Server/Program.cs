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

builder.Services.AddCors(options =>
{
    options.AddPolicy("EnableReact", app =>
    {
        app.WithOrigins("http://localhost:3000", "http://localhost:5173") // Puertos del front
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

app.UseAuthentication();
app.UseAuthorization();

app.Run();



