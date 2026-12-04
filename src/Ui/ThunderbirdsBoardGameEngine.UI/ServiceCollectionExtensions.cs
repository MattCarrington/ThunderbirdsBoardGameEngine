using ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.Mappers;
using ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.Services;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.Mappers;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.Services;
using ThunderbirdsBoardGameEngine.UI.Features.Movement.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Movement.Mappers;
using ThunderbirdsBoardGameEngine.UI.Features.Movement.Services;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Services;

namespace ThunderbirdsBoardGameEngine.UI
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddUiServices(this IServiceCollection services)
        {
            services.AddScoped<IDisasterCardService, DisasterCardService>();
            services.AddScoped<ICharacterService, CharacterService>();
            services.AddScoped<IRescueCalculationModifierService, RescueCalculationModifierService>();
            services.AddScoped<IRescueClientService, RescueClientService>();
            services.AddScoped<IThunderbirdMovementOptionsService, ThunderbirdMovementOptionsService>();
            services.AddScoped<IMovementClientService, MovementClientService>();
            services.AddScoped<IEventCardMovementService, EventCardMovementService>();
            services.AddScoped<IFabCardService, FabCardService>();
            services.AddScoped<IEventCardService, EventCardService>();

            services.AddScoped<IGameService, GameService>();

            services.AddSingleton<DisasterCardMapper>();
            services.AddSingleton<MovementResultMapper>();
            services.AddSingleton<MovementLocationOptionsMapper>();
            services.AddSingleton<GameDashboardMapper>();

            return services;
        }
    }
}
