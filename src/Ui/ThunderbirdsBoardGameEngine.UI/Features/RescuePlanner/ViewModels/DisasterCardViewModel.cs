namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels
{
    public sealed record DisasterCardViewModel(
        string Code,
        string DisplayName,
        int DifficultyNumber,
        string RescueType,
        string Location,
        IReadOnlyList<BonusConditionViewModel> BonusConditions,
        IReadOnlyList<RewardViewModel> Rewards
    );
}
