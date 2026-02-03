using FitnessService.BL.Interfaces;
using FitnessService.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessService.BL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
        {
            services.AddSingleton<IClientService, ClientService>();
            services.AddSingleton<ISubscriptionService, SubscriptionService>();
            return services;
        }
    }
}
