using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.CalculateRescueTarget.V1;
using ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.Interfaces
{
    public interface IRescueClientService
    {
        Task<CalculateRescueTargetResponseDto?> CalculateRescueTargetAsync(
            string disasterCardCode,
            IReadOnlyCollection<string> presentBonusKeys,
            string performingCharacterKey,
            IReadOnlyCollection<string> playedFabCardKeys,
            IReadOnlyCollection<string> activeEventCardKeys);

        Task<FabCardBonusViewModel?> GetFabCardBonusAsync(string disasterCardCode);
    }
}