using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ProjetDotNet.Server.Data;
using ProjetDotNet.Server.Hubs;
//using ProjetDotNet.Server.Services;
using ProjetDotNet.Server.Services.Interfaces;        // 🆕 AJOUTÉ
using ProjetDotNet.Server.Services.Implementations;   // 🆕 AJOUTÉ
using System.Text;
using ProjetDotNet.Server.Services.Implementations;


var builder = WebApplication.CreateBuilder(args);

// -------------------------
// DbContext
// -------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// -------------------------
// MVC + SignalR
// -------------------------
builder.Services.AddControllers();
builder.Services.AddSignalR();

// -------------------------
// 🆕 Service de nettoyage automatique des réservations expirées
// -------------------------
builder.Services.AddHostedService<ReservationCleanupService>();

// 🆕 SERVICES POUR LES BILLETS
builder.Services.AddScoped<IQRCodeService, QRCodeService>();
builder.Services.AddScoped<ITicketPdfService, TicketPdfService>();

// -------------------------
// CORS (Angular + front VS)
// -------------------------
const string CorsPolicy = "AllowFrontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        policy
            .WithOrigins(
                "https://127.0.0.1:49346",
                "http://localhost:4200",
                "https://localhost:4200"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// -------------------------
// Auth JWT
// -------------------------
var jwtSection = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSection["Key"]
    ?? throw new InvalidOperationException("JWT Key missing"));

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddAuthorization();

// -------------------------
// Swagger
// -------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// -------------------------
// Migrations auto (dev)
// -------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<SeatsHub>("/hubs/seats");

app.Run();