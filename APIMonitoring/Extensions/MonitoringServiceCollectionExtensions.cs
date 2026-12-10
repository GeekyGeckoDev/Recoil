using Application.IServices;
using Infrastructure.Repositories.Monitoring;
using Microsoft.Extensions.DependencyInjection;
using Monitoring.Application.IRepos;
using Monitoring.Application.IServices;
using Monitoring.Application.Services;
using Monitoring.Contracts.APIS;

namespace APIMonitoring.Extensions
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
            services.AddHttpClient<Monitoring.Contracts.APIS.IMonitoringRequestAlertHandler, MonitoringAlertApiClient>();
            services.AddHttpContextAccessor();



            return services;
        }
    }
}