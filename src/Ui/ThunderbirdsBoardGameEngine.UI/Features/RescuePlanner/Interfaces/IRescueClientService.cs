using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.CalculateRescueTarget.V1;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Interfaces
{
    public interface IRescueClientService
    {
        Task<CalculateRescueTargetResponseViewModel?> CalculateRescueTargetAsync(
            string disasterCardCode,
            IReadOnlyCollection<string> presentBonusKeys,
            string performingCharacterKey,
            IReadOnlyCollection<string> playedFabCardKeys,
            IReadOnlyCollection<string> activeEventCardKeys);

        Task<FabCardBonusViewModel?> GetFabCardBonusAsync(string disasterCardCode);
    }
}