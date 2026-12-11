using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Interfaces
{
    public interface IEventCardMovementService
    {
        IReadOnlyList<CardModifierViewModel> GetBlockedMovementEventCards();

        IReadOnlyList<CardModifierViewModel> GetSpeedModificationEventCards();
    }
}