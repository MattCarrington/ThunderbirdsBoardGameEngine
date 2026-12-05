using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Interfaces
{
    public interface IRescuePlannerCardOptionsService
    {
        IReadOnlyList<CardModifierViewModel> GetEventCards();

        IReadOnlyList<CardModifierViewModel> GetFabCards();
    }
}