using MediatR;
using Microsoft.Extensions.DependencyInjection;
using ThunderbirdsBoardGameEngine.Rules.Application.Movement.Interfaces;
using ThunderbirdsBoardGameEngine.Rules.Application.Movement.MapTraversal;
using ThunderbirdsBoardGameEngine.Rules.Application.Rescue.CalculateRescueTarget;
using ThunderbirdsBoardGameEngine.Rules.Application.Rescue.Interfaces;
using ThunderbirdsBoardGameEngine.Rules.Application.TransferCharacters.Interfaces;
using ThunderbirdsBoardGameEngine.Rules.Application.TransferCharacters.TransferValidation;
using ThunderbirdsBoardGameEngine.Rules.Application.Validators;
using ThunderbirdsBoardGameEngine.Rules.Domain.EventCards;
using ThunderbirdsBoardGameEngine.Rules.Domain.FabCards;
using ThunderbirdsBoardGameEngine.Rules.Domain.Movement.Evaluation;
using ThunderbirdsBoardGameEngine.Rules.Domain.Movement.Routing;
using ThunderbirdsBoardGameEngine.Rules.Domain.Movement.Speed;
using ThunderbirdsBoardGameEngine.Rules.Domain.Movement.Topology;
using ThunderbirdsBoardGameEngine.Rules.Domain.Rescue.Calculation;
using ThunderbirdsBoardGameEngine.Rules.Domain.Rescue.Modifiers;
using ThunderbirdsBoardGameEngine.Rules.Domain.Rescue.Registries;
using ThunderbirdsBoardGameEngine.Rules.Domain.TransferCharacters.Evaluation;
using ThunderbirdsBoardGameEngine.Rules.Infrastructure.Lookups;

namespace ThunderbirdsBoardGameEngine.Rules.Infrastructure
{
    /// <summary>
    /// Provides extension methods for registering rule-related services with an <see cref="IServiceCollection"/>.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds core rescue rules services and dependencies to the specified service collection.
        /// </summary>
        /// <remarks>This method registers MediatR handlers and singleton services required for rescue
        /// rules processing. Call this method during application startup to enable rescue rules
        /// functionality.</remarks>
        /// <param name="services">The service collection to which the rescue rules services will be added. Cannot be null.</param>
        /// <returns>The same <see cref="IServiceCollection"/> instance that was provided, with rescue rules services registered.</returns>
        public static IServiceCollection AddRules(this IServiceCollection services)
        {
            services.AddMediatR(typeof(CalculateRescueTargetHandler).Assembly);

            services.AddSingleton<IDisasterCatalogLookup, ReferenceDisasterCatalogLookup>();
            services.AddSingleton<ICharacterCatalogLookup, ReferenceCharacterCatalogLookup>();
            services.AddSingleton<ILocationDefinitionLookup, ReferenceLocationDefinitionLookup>();
            services.AddSingleton<IMapEdgeDefinitionLookup, ReferenceMapEdgeDefinitionLookup>();
            services.AddSingleton<IFabCardCatalogLookup, ReferenceFabCardCatalogLookup>();
            services.AddSingleton<IEventCardCatalogLookup, ReferenceEventCardCatalogLookup>();

            services.AddSingleton<IEventCardValidator, EventCardValidator>();

            RegisterThunderbirdLookup(services);

            RegisterRescueServices(services);
            RegisterMovementServices(services);
            RegisterMovementSpeedModifierSources(services);
            RegisterMovementTopologyModifierSources(services);
            RegisterCharacterTransferServices(services);

            return services;
        }

        private static void RegisterThunderbirdLookup(IServiceCollection services)
        {
            services.AddSingleton<ReferenceThunderbirdDefinitionLookup>();

            services.AddSingleton<IThunderbirdMovementDefinitionLookup>(
                provider => provider.GetRequiredService<ReferenceThunderbirdDefinitionLookup>());

            services.AddSingleton<IThunderbirdTransferDefinitionLookup>(
                provider => provider.GetRequiredService<ReferenceThunderbirdDefinitionLookup>());
        }

        private static void RegisterRescueServices(IServiceCollection services)
        {
            services.AddSingleton<RescueTargetCalculator>();
            services.AddSingleton<ProbabilityCalculator>();
            services.AddSingleton<ICalculateRescueTargetResolutionService, CalculateRescueTargetResolutionService>();

            services.AddSingleton<IFabCardRescueModifierSourceRegistry, FabCardRescueModifierSourceRegistry>();
            services.AddSingleton<ICardBonusModifierSourceRegistry, CardBonusModifierSourceRegistry>();
            services.AddSingleton<ICardRescueModifierSource, TheHoodInterferes>();

            services.AddSingleton<AstronautSpacewalk>();
            services.AddSingleton<ICardRescueModifierSource>(
                sp => sp.GetRequiredService<AstronautSpacewalk>());
            services.AddSingleton<IFabCardRescueModifierSource>(
                sp => sp.GetRequiredService<AstronautSpacewalk>());

            services.AddSingleton<PersonalHoverjet>();
            services.AddSingleton<ICardRescueModifierSource>(
                sp => sp.GetRequiredService<PersonalHoverjet>());
            services.AddSingleton<IFabCardRescueModifierSource>(
                sp => sp.GetRequiredService<PersonalHoverjet>());

            services.AddSingleton<RemoteControlHoverCamera>();
            services.AddSingleton<ICardRescueModifierSource>(
                sp => sp.GetRequiredService<RemoteControlHoverCamera>());
            services.AddSingleton<IFabCardRescueModifierSource>(
                sp => sp.GetRequiredService<RemoteControlHoverCamera>());

            services.AddSingleton<UnderwaterSealingUnit>();
            services.AddSingleton<ICardRescueModifierSource>(
                sp => sp.GetRequiredService<UnderwaterSealingUnit>());
            services.AddSingleton<IFabCardRescueModifierSource>(
                sp => sp.GetRequiredService<UnderwaterSealingUnit>());
        }

        private static void RegisterMovementServices(IServiceCollection services)
        {
            services.AddSingleton<IValidateMovementResolutionService, ValidateMovementResolutionService>();
            services.AddSingleton<IRouteFinder, BreadthFirstRouteFinder>();
            services.AddSingleton<MovementEvaluator>();
            services.AddSingleton<ActionPointCalculator>();
        }

        private static void RegisterMovementSpeedModifierSources(IServiceCollection services)
        {
            services.AddSingleton<IMovementSpeedModifierSourceRegistry, MovementSpeedModifierSourceRegistry>();
            services.AddSingleton<IMovementSpeedModifierSource, AttackOfTheZombites>();
            services.AddSingleton<IMovementSpeedModifierSource, UsnSentinelMissileStrike>();
            services.AddSingleton<IMovementSpeedModifierSource, RocketMalfunction>();
        }

        private static void RegisterMovementTopologyModifierSources(IServiceCollection services)
        {
            services.AddSingleton<IEffectiveTopographyResolver, EffectiveTopographyResolver>();
            services.AddSingleton<IMovementTopologyModifierSourceRegistry, MovementTopologyModifierSourceRegistry>();
            services.AddSingleton<IMovementTopologyModifierSource, IcelandicVolcanoEruption>();
        }

        private static void RegisterCharacterTransferServices(IServiceCollection services)
        {
            services.AddSingleton<TransferCharacterEvaluator>();
            services.AddSingleton<IValidateCharacterTransferResolutionService, ValidateCharacterTransferResolutionService>();
        }
    }
}
