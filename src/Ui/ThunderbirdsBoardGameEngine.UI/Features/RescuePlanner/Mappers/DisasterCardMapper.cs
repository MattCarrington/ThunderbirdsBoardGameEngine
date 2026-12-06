using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Model;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Mappers
{
    public sealed class DisasterCardMapper
    {
        private readonly ILocationDefinitionCatalog _locationDefinitionCatalog;
        private readonly IDisasterBonusKeyDefinitionCatalog _disasterBonusKeyDefinitionCatalog;

        public DisasterCardMapper(ILocationDefinitionCatalog locationDefinitionCatalog, IDisasterBonusKeyDefinitionCatalog disasterBonusKeyDefinitionCatalog)
        {
            _locationDefinitionCatalog = locationDefinitionCatalog;
            _disasterBonusKeyDefinitionCatalog = disasterBonusKeyDefinitionCatalog;
        }

        public DisasterCardViewModel Map(ReferenceDisasterDefinition disaster)
        {
            return new DisasterCardViewModel(
                Code: disaster.Code.ToString(),
                DisplayName: disaster.DisplayName,
                DifficultyNumber: disaster.DifficultyNumber,
                RescueType: disaster.RescueType.ToString(),
                Location: _locationDefinitionCatalog.GetByCode(disaster.Location).DisplayName,
                BonusConditions: disaster.Bonuses.Select(MapBonus).ToList(),
                Rewards: disaster.Rewards.Select(MapReward).ToList()
            );
        }

        private BonusConditionViewModel MapBonus(ReferenceDisasterBonus bonusCondition)
        {
            string? locationText = null;

            if (bonusCondition.Location.HasValue)
            {
                locationText = GetLocationDisplayText(bonusCondition.Location.Value);
            }

            var disasterBonusKeyDefinition = _disasterBonusKeyDefinitionCatalog.GetByCode(bonusCondition.Key);

            var description = bonusCondition.Location.HasValue
                ? $"{disasterBonusKeyDefinition.DisplayName} (+{bonusCondition.Value}) (if {locationText})"
                : $"{disasterBonusKeyDefinition.DisplayName} (+{bonusCondition.Value})";

            return new BonusConditionViewModel(
                Key: bonusCondition.Key.ToString(),
                Description: description
            );
        }

        private string GetLocationDisplayText(LocationCode locationCode)
        {
            if (locationCode == KnownLocationCodes.GeoStationaryOrbit)
            {
                return "on Thunderbird 5";
            }

            return $"in {_locationDefinitionCatalog.GetByCode(locationCode).DisplayName}";
        }

        private static RewardViewModel MapReward(ReferenceDisasterReward reward)
        {
            if (reward is ReferenceDisasterReward.SpecificToken specificToken)
            {
                return new RewardViewModel(
                    Description: $"{specificToken.Token}"
                );
            }

            return new RewardViewModel(
                Description: "Player Choice"
            );
        }
    }
}
