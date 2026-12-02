using APIMonitoring.Extensions;
using Application.IServices;
using Microsoft.Extensions.DependencyInjection;
using Monitoring.Application.Interfaces.Repositories;
using Monitoring.Application.IServices;
using Monitoring.Application.Services;
using Monitoring.Contracts.APIS;
using Recoil.Infrastructure.Repositories.Monitoring;

namespace Monitoring.API.Extensions
{
    public static class MonitoringServiceCollectionExtensions
    {
        public static IServiceCollection AddMonitoringServices(
            this IServiceCollection services)
        {
            services.AddSignalR();

            services.AddScoped<
                IMonitoringNotifier, SignalRMonitoringNotifier>();

            services.AddScoped<IMonitoringEventRepository,MonitoringEventRepository>();
            services.AddScoped<IMonitoringEventService, MonitoringEventService>();
            services.AddScoped<IMonitoringSeverityEvaluator, MonitoringSeverityEvaluator>();
            services.AddHttpClient<Contracts.APIS.IMonitoringRequestAlertHandler, MonitoringAlertApiClient>();
            services.AddHttpContextAccessor();



            return services;
        }
    }
}