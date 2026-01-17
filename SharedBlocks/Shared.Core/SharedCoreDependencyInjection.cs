using DotNetEnv;
using DotNetEnv.Configuration;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedBlocks.Shared.Cache;
using SharedBlocks.Shared.Database;
using SharedBlocks.Shared.Domain;
using SharedBlocks.Shared.Domain.DTOs;
using SharedBlocks.Shared.Queue;
using SharedBlocks.Shared.Queue.MassTransit;

namespace SharedBlocks.Shared.Core
{
    
    public static class SharedCoreDependencyInjection
    {
        private static (string connectionString,
        int port,
        string userName,
        string password) GetRabbitMqConnectionString
        (IConfigurationRoot config)
        {
        return (
            connectionString: config["RABBITMQ_SERVICE_CONNECTION_STRING"] ?? throw new Exception("There is no connection string"),
            port: int.Parse(config["RABBITMQ_SERVICE_PORT"] ?? throw new Exception("There is no port")),
            userName: config["RABBITMQ_SERVICE_USERNAME"] ?? throw new Exception("There is no user name"),
            password: config["RABBITMQ_SERVICE_PASSWORD"] ?? throw new Exception("There is no password")
        );
        }
        public static (IServiceCollection services, IConfigurationRoot configs) AddSharedCore(this IServiceCollection services,
        ServicesType servicesType,
        out int envPort)
        {
            services.AddHttpContextAccessor();
            string location = Path.GetDirectoryName(typeof(SharedCoreDependencyInjection).Assembly.Location)
            ?? throw new Exception("There is no location");
            var config = new ConfigurationBuilder()
            .AddDotNetEnv(Path.Combine(location, ".env"))
            .Build();
            envPort = int.Parse(config[$"{servicesType}_PORT"] ?? throw new Exception("There is no port"));
            var allKeys = config.AsEnumerable();
            var dbs = allKeys.FirstOrDefault(x => x.Key.StartsWith($"{servicesType}_DATABASE")).Value
            ?? throw new Exception("There is no database name");
            var dbConnection = config["DATABASE_CONNECTION"]?? throw new Exception("There is no database connection");
            services.AddMemoryCache();
            services.AddSharedDatabase(dbConnection,dbs);
            services.AddSharedCache();
            var (connectionString, port, userName, password) = GetRabbitMqConnectionString(config);
            services.AddMassTransit();
            services.AddSharedQueue(
                connectionString
            );
            
            services.AddScoped<IEnterpriseServiceBus, EnterpriseServiceBus>();
            services.AddSharedDomain();
            
            return (services, config);
        }
    }
}