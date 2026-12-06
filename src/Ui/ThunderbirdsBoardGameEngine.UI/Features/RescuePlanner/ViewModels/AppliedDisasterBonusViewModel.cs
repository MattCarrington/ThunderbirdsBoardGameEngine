namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels
{
    public sealed record AppliedDisasterBonusViewModel(
        string SourceType,
        string DisplayName,
        int BonusAmount
    );
}
