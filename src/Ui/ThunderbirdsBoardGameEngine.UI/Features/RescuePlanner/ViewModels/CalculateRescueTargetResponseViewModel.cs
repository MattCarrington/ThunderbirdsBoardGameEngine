namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels
{
    public sealed record CalculateRescueTargetResponseViewModel(
        int TargetNumber,
        int TotalBonus,
        IReadOnlyCollection<AppliedDisasterBonusViewModel> AppliedDisasterBonuses,
        double SuccessProbability);
}
