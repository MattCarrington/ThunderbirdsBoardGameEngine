using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ThunderbirdsBoardGameEngine.GameState.Application;
using ThunderbirdsBoardGameEngine.GameState.Application.CreateGame;
using ThunderbirdsBoardGameEngine.GameState.Application.MoveThunderbird;
using ThunderbirdsBoardGameEngine.GameState.Application.TransferCharacters;
using ThunderbirdsBoardGameEngine.GameState.Infrastructure.GameStateIntegrity;
using ThunderbirdsBoardGameEngine.GameState.Infrastructure.Persistence;
using ThunderbirdsBoardGameEngine.GameState.Infrastructure.Persistence.Configuration;
using ThunderbirdsBoardGameEngine.GameState.Infrastructure.RulesValidation;

namespace ThunderbirdsBoardGameEngine.GameState.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddGameStatePersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<GameStatePersistenceOptions>()
                .Bind(configuration.GetSection(GameStatePersistenceOptions.SectionName))
                .ValidateOnStart();

            services.AddSingleton<IValidateOptions<GameStatePersistenceOptions>, GameStatePersistenceOptionsValidator>();

            services.AddDbContext<GameStateDbContext>((serviceProvider, options) =>
            {
                var persistenceOptions = serviceProvider.GetRequiredService<IOptions<GameStatePersistenceOptions>>().Value;
                options.UseNpgsql(persistenceOptions.ConnectionString);
            });

            services.AddScoped<IGameRepository, GameRepository>();
            services.AddSingleton<GameRecordMapper>();

            services.AddHealthChecks()
                .AddDbContextCheck<GameStateDbContext>(
                    name: "game-state-database",
                    tags: ["readiness"]);

            return services;
        }

        public static IServiceCollection AddGameStateIntegrity(this IServiceCollection services)
        {
            services.AddSingleton<IGameStateIntegrityValidator, ReferenceDataGameStateIntegrityValidator>();
            services.AddSingleton<ICharacterExistenceLookup, CharacterExistenceLookup>();
            services.AddSingleton<IPodVehicleCatalogLookup, PodVehicleCatalogLookup>();

            return services;
        }

        public static IServiceCollection AddGameStateRulesGateway(this IServiceCollection services)
        {
            services.AddScoped<IMovementRulesGateway, InProcessMovementRulesGateway>();
            services.AddScoped<ICharacterTransferRulesGateway, InProcessCharacterTransferRulesGateway>();
            return services;
        }

        public static IServiceCollection AddGameStateDatabaseMigrator(this IServiceCollection services)
        {
            services.AddScoped<IGameStateDatabaseMigrator, GameStateDatabaseMigrator>();
            return services;
        }
    }
}
