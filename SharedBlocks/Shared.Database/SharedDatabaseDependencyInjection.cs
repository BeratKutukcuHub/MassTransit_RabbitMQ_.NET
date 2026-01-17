using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace SharedBlocks.Shared.Database
{
    public static class SharedDatabaseDependencyInjection
    {
        public static IServiceCollection AddSharedDatabase(this IServiceCollection services, string connectionString, string dbName)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            services.AddSingleton<IMongoClient>(s => new MongoClient(connectionString));
                services.AddSingleton<IMongoDatabase>(s =>
                {
                    return s.GetRequiredService<IMongoClient>().GetDatabase(dbName);
                });
            return services;
        }
    }
}