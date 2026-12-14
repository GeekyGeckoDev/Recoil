
using APIMonitoring.Extensions;
using APIMonitoring.Hubs;
using Application.IRepos;
using Application.IServices;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Monitoring.Application.IRepos;
using Monitoring.Contracts.APIS;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RecoilDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<RecoilMonitoringDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MonitoringConnection")));
builder.Services.AddScoped<IAlertRepository, AlertRepository>();
builder.Services.AddScoped<IAlertService, AlertService>();
builder.Services.AddScoped<IAlertManager, AlertManager>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddSignalR();
builder.Services.AddScoped<IMIUnitOfWork, MUnitOfWork>();
builder.Services.AddScoped<MonitoringSeverityEvaluator>();
builder.Services.AddHttpClient<IMonitoringRequestAlertHandler, MonitoringAlertApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:AlertApi"]!);
});

builder.Services.AddMonitoringServices();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowUI", policy =>
    {
        policy.WithOrigins("https://localhost:7286", "http://localhost:5030")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseWhen(context =>
      app.Configuration.GetValue<bool?>("IsSwaggerUIEnabled") ?? false,
      appBuilder => appBuilder.UseSwaggerUI(options =>
      {
          options.SwaggerEndpoint("/openapi/v1.json", "StandardApi-v1");
      }));
}


app.MapHub<MonitoringHub>("/hubs/monitoring");

app.UseHttpsRedirection();
app.UseCors("AllowUI");

app.UseAuthorization();

app.MapControllers();

app.Run();
