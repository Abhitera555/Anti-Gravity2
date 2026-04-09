using GreetingSystem.Data;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configure Entity Framework Core with PostgreSQL
var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(defaultConnection, b => b.MigrationsAssembly("GreetingSystem.Data")));

// Configure Hangfire with PostgreSQL
var hangfireConnection = builder.Configuration.GetConnectionString("HangfireConnection");
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(c => c.UseNpgsqlConnection(hangfireConnection)));

builder.Services.AddHangfireServer();

// Configure JWT Authentication
var jwtSecret = builder.Configuration["Jwt:SecretKey"] ?? "FallbackSecretKeyThatIsLongEnoughShouldNotBeUsedInProd!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
    });

// Register Custom Services
builder.Services.AddHttpClient();
builder.Services.AddScoped<GreetingSystem.Services.Interfaces.IWhatsAppService, GreetingSystem.Services.Implementations.MetaWhatsAppService>();
builder.Services.AddScoped<GreetingSystem.Services.Implementations.ITemplateEngineService, GreetingSystem.Services.Implementations.TemplateEngineService>();
builder.Services.AddScoped<GreetingSystem.Services.Implementations.IAuthService, GreetingSystem.Services.Implementations.AuthService>();

// CORS (Allow Frontend to connect)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var builderApp = builder.Build();

// Configure the HTTP request pipeline.
if (builderApp.Environment.IsDevelopment())
{
    // Configure development tools if any
}

builderApp.UseHttpsRedirection();

builderApp.UseCors("AllowAll");

// Configure Static Files (wwwroot) to serve Angular application and uploads
builderApp.UseStaticFiles();

builderApp.UseRouting();
builderApp.UseAuthentication();
builderApp.UseAuthorization();

builderApp.UseHangfireDashboard("/hangfire");

// Setup Daily Background Job
RecurringJob.AddOrUpdate<GreetingSystem.Jobs.DailyGreetingWorker>(
    "daily-greetings-scheduler",
    worker => worker.ScheduleDailyGreetingsAsync(),
    Cron.Daily(18, 31) // 18:31 UTC logic for 12:01 AM IST
);

builderApp.MapControllers();

// Fallback to Angular index.html for SPA routing
builderApp.MapFallbackToFile("index.html");

builderApp.Run();
