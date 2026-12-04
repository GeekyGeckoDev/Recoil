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
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RecoilDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddSignalR();
builder.Services.AddAlertServices();

//Infrastructure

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

builder.Services.AddScoped<IAlertService, AlertService>();

builder.Services.AddScoped<
    IUnitOfWork,
    UnitOfWork>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHub<AlertMonitoringHub>("/hubs/alerting");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
