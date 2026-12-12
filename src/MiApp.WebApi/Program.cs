using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiApp.Application;
using MiApp.Application.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Infrastructure;
using MiApp.Infrastructure.Middleware;
using MiApp.Infrastructure.Persistence.Contexts;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ── Framework (Unit 2) ──
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // "Authorize" button in Swagger UI to send the JWT (Unit 6, section 8.9)
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste only the token (without the word Bearer)"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ── Application: MediatR + FluentValidation + ValidationBehavior (Units 3 and 5) ──
builder.Services.AddApplication();

// ── Infrastructure: DbContext, repositories, services (Unit 4) ──
builder.Services.AddInfrastructure(builder.Configuration);

// ── Global error handling (Unit 5) ──
builder.Services
    .AddExceptionHandler<GlobalExceptionHandler>()
    .AddProblemDetails();

// ── JWT security (Unit 6) ──
// The key is NOT in appsettings.json: it comes from User Secrets (dev) or the Jwt__Key env variable (prod)
var jwtKey = config["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException(
        "Missing 'Jwt:Key' (min 32 chars). Set it with: " +
        "dotnet user-secrets set \"Jwt:Key\" \"<key>\" --project src/MiApp.WebApi");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = config["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = config["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

// ── CORS for the frontend ──
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Development only: apply pending migrations and seed test users
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

    db.Database.Migrate();

    if (!db.Usuarios.Any(u => u.NombreUsuario == "test"))
        db.Usuarios.Add(Usuario.Create("test", "test@test.com", hasher.Hash("test1"), Usuario.RolAdmin));

    if (!db.Usuarios.Any(u => u.NombreUsuario == "usuario"))
        db.Usuarios.Add(Usuario.Create("usuario", "usuario@test.com", hasher.Hash("usuario1"), Usuario.RolUser));

    db.SaveChanges();
}

// ── HTTP pipeline (order matters) ──
app.UseExceptionHandler();          // 1st: wraps the whole chain (Unit 5)

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");            // before auth so preflight requests are answered
app.UseAuthentication();            // who are you?
app.UseAuthorization();             // what can you do?
app.MapControllers();

app.Run();
