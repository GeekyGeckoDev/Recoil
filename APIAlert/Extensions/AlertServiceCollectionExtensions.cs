using Application.Common.Events;
using Application.Common.Events.EventHandlers;
using Application.IRepos;
using Application.IServices;
using Application.Services;
using Domain.Events.Alerts;
using Infrastructure;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Monitoring.Contracts.APIS;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIAlert.Extensions
{
    public static class AlertServiceCollectionExtensions 
    {
        public static IServiceCollection AddAlertServices(this IServiceCollection services)
        {
            services.AddScoped<IMonitoringAlertHandler, MonitoringAlertHandler>();
            services.AddScoped<IAlertService, AlertService>();
            services.AddScoped<IAlertRepository, AlertRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IIncidentService, IncidentService>();
            services.AddScoped<IAssignmentManager, AssignmentManager>();
            services.AddHttpContextAccessor();
            services.AddScoped<IIncidentRepository, IncidentRepository>();
            services.AddScoped<IIncidentAssignmentService, IncidentAssignmentService>();
            services.AddScoped<IInicidentAssignmentRepository, IncidentAssignmentRepository>();
            services.AddScoped<IAssignmentManager, AssignmentManager>();
            services.AddScoped<ISignalRMonitoringAlert, SignalRMonitoringAlert>();
            services.AddScoped<
    IDomainEventHandler<AlertCreatedEvent>,
    CreateIncidentFromAlertHandler>();


            return services;
        }
    }
}
