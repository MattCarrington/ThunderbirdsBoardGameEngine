using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Services
{
    public class MovementPlannerCardOptionsService : IMovementPlannerCardOptionsService
    {
        private readonly IEventCardDefinitionCatalog _eventCardDefinitionCatalog;

        public MovementPlannerCardOptionsService(IEventCardDefinitionCatalog eventCardDefinitionCatalog)
        {
            _eventCardDefinitionCatalog = eventCardDefinitionCatalog ?? throw new ArgumentNullException(nameof(eventCardDefinitionCatalog));
        }

        public IReadOnlyList<CardModifierViewModel> GetSpeedModificationEventCards()
        {
            CardCode[] eventCards =
            [
                KnownEventCardCodes.AttackOfTheZombites,
                KnownEventCardCodes.UsnSentinelMissileStrike,
                KnownEventCardCodes.RocketMalfunction
            ];

            return eventCards
                .Select(code => new CardModifierViewModel(
                    code.Value,
                    _eventCardDefinitionCatalog.GetByCode(code).DisplayName))
                .ToArray();
        }

        public IReadOnlyList<CardModifierViewModel> GetBlockedMovementEventCards()
        {
            CardCode[] eventCards =
            [
                KnownEventCardCodes.IcelandicVolcanoEruption
            ];

            return eventCards
                .Select(code => new CardModifierViewModel(
                    code.Value,
                    _eventCardDefinitionCatalog.GetByCode(code).DisplayName))
                .ToArray();
        }
    }
}
