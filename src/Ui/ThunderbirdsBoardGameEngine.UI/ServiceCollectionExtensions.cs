using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.Mappers;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.Services;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Mappers;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Services;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Mappers;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Services;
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
            services.AddScoped<IRescuePlannerCardOptionsService, RescuePlannerCardOptionsService>();
            services.AddScoped<IRescueClientService, RescueClientService>();
            services.AddScoped<IThunderbirdMovementOptionsService, ThunderbirdMovementOptionsService>();
            services.AddScoped<IMovementClientService, MovementClientService>();
            services.AddScoped<IMovementPlannerCardOptionsService, MovementPlannerCardOptionsService>();
            services.AddScoped<IFabCardService, FabCardService>();
            services.AddScoped<IEventCardService, EventCardService>();

            services.AddScoped<IGameService, GameService>();

            services.AddSingleton<DisasterCardMapper>();
            services.AddSingleton<RescueClientMapper>();
            services.AddSingleton<MovementResultMapper>();
            services.AddSingleton<MovementLocationOptionsMapper>();
            services.AddSingleton<GameDashboardMapper>();

            return services;
        }
    }
}
