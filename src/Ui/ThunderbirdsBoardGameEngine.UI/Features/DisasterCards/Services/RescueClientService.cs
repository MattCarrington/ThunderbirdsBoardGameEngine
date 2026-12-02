using ThunderbirdsBoardGameEngine.Rules.Client.Interfaces.V1;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.CalculateRescueTarget.V1;
using ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.Services
{
    public class RescueClientService : IRescueClientService
    {
        private readonly IRescueClient _rescueClient;

        private readonly Dictionary<string, FabCardBonusViewModel> _fabCardBonusCache = new();

        public RescueClientService(IRescueClient rescueClient)
        {
            _rescueClient = rescueClient;
        }

        public async Task<CalculateRescueTargetResponseDto?> CalculateRescueTargetAsync(
            string disasterCardCode,
            IReadOnlyCollection<string> presentBonusKeys,
            string performingCharacterKey,
            IReadOnlyCollection<string> playedFabCardKeys,
            IReadOnlyCollection<string> activeEventCardKeys)
        {
            var request = new CalculateRescueTargetRequestDto
            {
                PresentDisasterBonusKeys = presentBonusKeys,
                PerformingCharacterKey = performingCharacterKey,
                PlayedFabCardKeys = playedFabCardKeys,
                ActiveEventCardKeys = activeEventCardKeys
            };

            var result = await _rescueClient.CalculateRescueTargetAsync(disasterCardCode, request);

            return result.Success ? result.Data : null;
        }

        public async Task<FabCardBonusViewModel?> GetFabCardBonusAsync(string disasterCardCode)
        {
            ArgumentException.ThrowIfNullOrEmpty(disasterCardCode, nameof(disasterCardCode));

            if (_fabCardBonusCache.TryGetValue(disasterCardCode, out var cachedBonus))
            {
                return cachedBonus;
            }

            var result = await _rescueClient.DetermineFabCardBonusAsync(disasterCardCode);

            if (!result.Success || result.Data is null)
            {
                return null;
            }

            var fabCardBonus = new FabCardBonusViewModel(result.Data.FabCardCode, result.Data.BonusValue);

            _fabCardBonusCache[disasterCardCode] = fabCardBonus;

            return fabCardBonus;
        }
    }
}
