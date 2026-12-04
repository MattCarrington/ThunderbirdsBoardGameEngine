using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.Services
{
    public class RescuePlannerCardOptionsService : IRescuePlannerCardOptionsService
    {
        private readonly IFabCardDefinitionCatalog _fabCardDefinitionCatalog;
        private readonly IEventCardDefinitionCatalog _eventCardDefinitionCatalog;

        public RescuePlannerCardOptionsService(
            IFabCardDefinitionCatalog fabCardDefinitionCatalog,
            IEventCardDefinitionCatalog eventCardDefinitionCatalog)
        {
            _fabCardDefinitionCatalog = fabCardDefinitionCatalog ?? throw new ArgumentNullException(nameof(fabCardDefinitionCatalog));
            _eventCardDefinitionCatalog = eventCardDefinitionCatalog ?? throw new ArgumentNullException(nameof(eventCardDefinitionCatalog));
        }

        public IReadOnlyList<CardModifierViewModel> GetFabCards()
        {
            CardCode[] fabCards =
            [
                KnownFabCardCodes.RemoteControlHoverCamera,
                KnownFabCardCodes.PersonalHoverjet,
                KnownFabCardCodes.UnderwaterSealingUnit,
                KnownFabCardCodes.AstronautSpacewalk
            ];

            return fabCards
                .Select(code => new CardModifierViewModel(
                    code.Value,
                    _fabCardDefinitionCatalog.GetByCode(code).DisplayName))
                .ToArray();
        }

        public IReadOnlyList<CardModifierViewModel> GetEventCards()
        {
            CardCode[] supportedCards =
            [
                KnownEventCardCodes.TheHoodInterferes,
                KnownEventCardCodes.TheHoodsHypnoticEyes
            ];

            return supportedCards
                .Select(code => new CardModifierViewModel(
                    code.Value,
                    _eventCardDefinitionCatalog.GetByCode(code).DisplayName))
                .ToArray();
        }
    }
}
