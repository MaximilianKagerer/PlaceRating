using WebAPI.ApiClients;
using WebAPI.Services;
using WebAPI.Properties;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using WebAPI.Datenbank;
using System.Text;
using Polly;

var builder = WebApplication.CreateBuilder(args);
var apiKey = builder.Configuration["JwtSettings:Key"];

if (string.IsNullOrWhiteSpace(apiKey))
    throw new InvalidOperationException("JWT-Schlüssel (apiKey) fehlt in der Konfiguration.");

builder.Services.Configure<GooglePlacesOptions>(
    builder.Configuration.GetSection("GooglePlacesAPI"));
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings"));

builder.Services.AddHttpClient<IApiClientGooglePlaces, ApiClientGooglePlaces>()
    .SetHandlerLifetime(TimeSpan.FromMinutes(5))
    .AddTransientHttpErrorPolicy(policy =>
        policy.WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))))
    .ConfigureHttpClient(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(10);
        client.BaseAddress = new Uri("https://maps.googleapis.com/maps/api/place/");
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
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(apiKey)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen( c =>
{
    // Konfig um VerifyToken Funktion im Swagger zu testen
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Geben Sie 'Bearer' gefolgt von Ihrem JWT ein. Beispiel: 'Bearer eyJhbGci...'"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

//Services
builder.Services.AddScoped<IGooglePlacesServices, GooglePlacesServices>();
builder.Services.AddScoped<IDbAuthenticationService, DbAuthenticationService>();

// Clients und Repositorys 
builder.Services.AddScoped<IApiClientGooglePlaces, ApiClientGooglePlaces>();
builder.Services.AddScoped<IDbUserRepository, DbUserRepository>();
builder.Services.AddHttpClient<ApiClientGooglePlaces>();
builder.Services.AddDbContext<DbContextClass>(options => options.UseSqlite("Data Source=WebAPI_database.db"));

//Konfig für Autorisierung und Authentifizierung
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(policy =>
    policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

