using APIAlert.Extensions;
using APIAlert.Hubs;
using Application.Common.Events;
using Application.Common.Events.EventHandlers;
using Application.IRepos;
using Application.IServices;
using Application.Services;
using Domain.Events.Alerts;
using Infrastructure;
using Infrastructure.Events;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RecoilDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var signingKey = builder.Configuration["Jwt:SigningKey"]
    ?? throw new InvalidOperationException("JWT Signing Key is missing.");

var keyBytes = Convert.FromBase64String(signingKey);

var fingerprint = Convert.ToHexString(
    SHA256.HashData(keyBytes));

Console.WriteLine($"JWT key fingerprint: {fingerprint}");


// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddSignalR();
builder.Services.AddAlertServices();

//Infrastructure

builder.Services.AddScoped<IConfigRepository, ConfigRepository>();
builder.Services.AddScoped<IConfigService, ConfigService>();
builder.Services.AddScoped<IConfigManager, ConfigManager>();

builder.Services.AddScoped<
    IDomainEventDispatcher,
    DomainEventDispatcher>();

builder.Services.AddScoped<
    IDomainEventHandler<AlertCreatedEvent>,
    CreateIncidentFromAlertHandler>();
builder.Services.AddScoped<IAssignmentManager, AssignmentManager>();
builder.Services.AddScoped<IAlertManager, AlertManager>();
builder.Services.AddScoped<IUserGetRepository, UserGetRepository>();
builder.Services.AddScoped<IUserGetService, UserGetService>();
builder.Services.AddScoped<ICorrelationService, CorrelationService>();

builder.Services.AddScoped<IEvaluationStateRepository, EvaluationStateRepository>();
builder.Services.AddScoped<IEvaluationStateService, EvaluationStateService>();
builder.Services.AddScoped<IEvaluateStateManager, EvaluateStateManager>();
builder.Services.AddScoped<IEvaluationValidator, EvaluationValidator>();

builder.Services.AddScoped<IPlaybookRepository, PlaybookRepository>();
builder.Services.AddScoped<IPlaybookStepRepository, PlaybookStepRepository>();
builder.Services.AddScoped<IPlaybookService, PlaybookService>();
builder.Services.AddScoped<IPlaybookStepService, PlaybookStepService>();
builder.Services.AddScoped<IPlaybookManager, PlaybookManager>();

builder.Services.AddScoped<IAlertService, AlertService>();

builder.Services.AddScoped<
    IUnitOfWork,
    UnitOfWork>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                var token = context.Request.Headers.Authorization
                    .ToString()
                    .Replace("Bearer ", "");

                var parts = token.Split('.');

                var signatureInput = Encoding.ASCII.GetBytes(
                    $"{parts[0]}.{parts[1]}");

                var expectedSignature = HMACSHA512.HashData(
                    keyBytes,
                    signatureInput);

                var actualSignature = Convert.FromBase64String(
                    parts[2]
                        .Replace('-', '+')
                        .Replace('_', '/')
                        .PadRight((parts[2].Length + 3) / 4 * 4, '='));

                var signatureMatches = CryptographicOperations.FixedTimeEquals(
                    expectedSignature,
                    actualSignature);

                Console.WriteLine($"Expected signature length: {expectedSignature.Length}");
                Console.WriteLine($"Actual signature length: {actualSignature.Length}");
                Console.WriteLine($"SIGNATURE MATCHES: {signatureMatches}");
                var tokenHandler = new JwtSecurityTokenHandler();

                try
                {
                    tokenHandler.ValidateToken(
                        token,
                        new TokenValidationParameters
                        {
                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                            ValidateIssuer = false,
                            ValidateAudience = false,
                            ValidateLifetime = false
                        },
                        out var validatedToken);

                    Console.WriteLine("MANUAL SIGNATURE VALIDATION SUCCEEDED");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"MANUAL SIGNATURE VALIDATION FAILED: {ex}");
                }

                Console.WriteLine(context.Exception);
                return Task.CompletedTask;
            }
        };

    });


builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHub<AlertMonitoringHub>("/hubs/alerting");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
