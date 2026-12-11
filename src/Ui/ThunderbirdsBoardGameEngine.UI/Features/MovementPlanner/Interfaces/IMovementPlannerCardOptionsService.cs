using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Interfaces
{
    public interface IMovementPlannerCardOptionsService
    {
        IReadOnlyList<CardModifierViewModel> GetBlockedMovementEventCards();

        IReadOnlyList<CardModifierViewModel> GetSpeedModificationEventCards();
    }
}