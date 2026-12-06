using ThunderbirdsBoardGameEngine.Rules.Client.Interfaces.V1;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.CalculateRescueTarget.V1;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Mappers;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Services
{
    public class RescueClientService : IRescueClientService
    {
        private readonly IRescueClient _rescueClient;
        private readonly RescueClientMapper _rescueClientMapper;

        private readonly Dictionary<string, FabCardBonusViewModel> _fabCardBonusCache = new();

        public RescueClientService(IRescueClient rescueClient, RescueClientMapper rescueClientMapper)
        {
            _rescueClient = rescueClient;
            _rescueClientMapper = rescueClientMapper;
        }

        public async Task<CalculateRescueTargetResponseViewModel?> CalculateRescueTargetAsync(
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

            if (!result.Success || result.Data is null)
            {
                return null;
            }

            return _rescueClientMapper.Map(result.Data);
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
