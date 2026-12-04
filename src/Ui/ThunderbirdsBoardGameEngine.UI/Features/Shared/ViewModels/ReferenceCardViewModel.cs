namespace ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels
{
    public sealed record ReferenceCardViewModel(
        string Code,
        string DisplayName,
        string EffectDescription,
        string? InstructionalText);
}
