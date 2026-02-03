using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using FitnessService.DL.Interfaces;
using FitnessService.DL.Repositories;
using FitnessService.Models.Configurations;
using MongoDB.Driver;

namespace FitnessService.DL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataLayer(this IServiceCollection services, IConfiguration configuration)
        {
            var useInMemory = configuration.GetValue<bool>("UseInMemoryStorage");
            if (useInMemory)
            {
                services.AddSingleton<IClientRepository, InMemoryClientRepository>();
                services.AddSingleton<ISubscriptionRepository, InMemorySubscriptionRepository>();
            }
            else
            {
                services.AddSingleton<IClientRepository, ClientRepository>();
                services.AddSingleton<ISubscriptionRepository, SubscriptionRepository>();
            }
            return services;
        }

        public static IServiceCollection AddConfigurations(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MongoDbConfiguration>(configuration.GetSection("MongoDbConfiguration"));

            var mongoConfig = configuration.GetSection("MongoDbConfiguration").Get<MongoDbConfiguration>();
            if (mongoConfig != null)
            {
                services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoConfig.ConnectionString));
            }
            else
            {
                services.AddSingleton<IMongoClient>(_ => new MongoClient());
            }

            return services;
        }
    }
}
