using System.Text;
using System.Text.Json.Serialization;
using Takwene.Api.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Takwene.Application.Services;
using Takwene.Infrastructure;
using Takwene.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var issuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Jwt:Issuer must be configured.");
var audience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Jwt:Audience must be configured.");
var signingKey = builder.Configuration["Jwt:SigningKey"]
    ?? throw new InvalidOperationException("Configure Jwt:SigningKey with user-secrets or an environment variable.");
if (Encoding.UTF8.GetByteCount(signingKey) < 32)
{
    throw new InvalidOperationException("Jwt:SigningKey must contain at least 32 UTF-8 bytes.");
}

var connectionString = builder.Configuration.GetConnectionString("Takwene")
    ?? throw new InvalidOperationException("ConnectionStrings:Takwene must be configured.");

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddScoped<IArtistService, ArtistService>();
builder.Services.AddScoped<ITrackService, TrackService>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
builder.Services.AddTakweneInfrastructure(connectionString);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        options.MapInboundClaims = false;
    });
builder.Services.AddAuthorization();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Takwene Track Management API",
        Version = "v1"
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter a JWT access token. Swagger adds the Bearer prefix.",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
});
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options => options.AddPolicy(
        "AngularDevelopment",
        policy => policy
            .WithOrigins("https://localhost:58629", "http://localhost:58629")
            .AllowAnyHeader()
            .AllowAnyMethod()));
}

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TakweneDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var availableMigrations = dbContext.Database.GetMigrations().ToArray();

    logger.LogInformation(
        "Ensuring the Takwene database exists and applying up to {MigrationCount} migration(s).",
        availableMigrations.Length);

    await dbContext.Database.MigrateAsync();

    var appliedMigrations = await dbContext.Database.GetAppliedMigrationsAsync();
    var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
    logger.LogInformation(
        "Takwene database is ready. {AppliedCount} migration(s) applied; {PendingCount} pending.",
        appliedMigrations.Count(),
        pendingMigrations.Count());

    if (pendingMigrations.Any())
    {
        throw new InvalidOperationException("Database migration completed with pending migrations.");
    }
}

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("AngularDevelopment");
}

app.UseDefaultFiles();
app.MapStaticAssets();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("/index.html");

app.Run();

public partial class Program { }
