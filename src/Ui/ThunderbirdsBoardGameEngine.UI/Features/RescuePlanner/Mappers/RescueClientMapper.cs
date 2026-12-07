using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.CalculateRescueTarget.V1;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Mappers
{
    public sealed class RescueClientMapper
    {
        private readonly IDisasterBonusKeyDefinitionCatalog _disasterBonusKeyDefinitionCatalog;
        private readonly ICharacterDefinitionCatalog _characterDefinitionCatalog;
        private readonly IFabCardDefinitionCatalog _fabCardDefinitionCatalog;
        private readonly IEventCardDefinitionCatalog _eventCardDefinitionCatalog;

        public RescueClientMapper(
            IDisasterBonusKeyDefinitionCatalog disasterBonusKeyDefinitionCatalog,
            ICharacterDefinitionCatalog characterDefinitionCatalog,
            IFabCardDefinitionCatalog fabCardDefinitionCatalog,
            IEventCardDefinitionCatalog eventCardDefinitionCatalog)
        {
            _disasterBonusKeyDefinitionCatalog = disasterBonusKeyDefinitionCatalog;
            _characterDefinitionCatalog = characterDefinitionCatalog;
            _fabCardDefinitionCatalog = fabCardDefinitionCatalog;
            _eventCardDefinitionCatalog = eventCardDefinitionCatalog;
        }

        public CalculateRescueTargetResponseViewModel Map(CalculateRescueTargetResponseDto responseDto)
        {
            return new CalculateRescueTargetResponseViewModel(
                TargetNumber: responseDto.TargetNumber,
                TotalBonus: responseDto.TotalBonus,
                AppliedDisasterBonuses: responseDto.AppliedDisasterBonuses.Select(MapAppliedDisasterBonus).ToList(),
                SuccessProbability: responseDto.SuccessProbability);
        }

        private AppliedDisasterBonusViewModel MapAppliedDisasterBonus(AppliedDisasterBonusDto appliedDisasterBonus)
        {
            return appliedDisasterBonus.SourceType switch
            {
                "disaster-card" => new AppliedDisasterBonusViewModel(
                    SourceType: "Disaster Card",
                    DisplayName: _disasterBonusKeyDefinitionCatalog.GetByCode(new(appliedDisasterBonus.BonusKey)).DisplayName,
                    BonusAmount: appliedDisasterBonus.BonusValue),
                "character-ability" => new AppliedDisasterBonusViewModel(
                    SourceType: "Character Ability",
                    DisplayName: _characterDefinitionCatalog.GetByCode(new(appliedDisasterBonus.BonusKey)).DisplayName,
                    BonusAmount: appliedDisasterBonus.BonusValue),
                "fab-card" => new AppliedDisasterBonusViewModel(
                    SourceType: "F.A.B. Card",
                    DisplayName: _fabCardDefinitionCatalog.GetByCode(new(appliedDisasterBonus.BonusKey)).DisplayName,
                    BonusAmount: appliedDisasterBonus.BonusValue),
                "event-card" => new AppliedDisasterBonusViewModel(
                    SourceType: "Event Card",
                    DisplayName: _eventCardDefinitionCatalog.GetByCode(new(appliedDisasterBonus.BonusKey)).DisplayName,
                    BonusAmount: appliedDisasterBonus.BonusValue),
                _ => throw new InvalidOperationException($"Unknown source type '{appliedDisasterBonus.SourceType}' for applied disaster bonus."),
            };
        }
    }
}
