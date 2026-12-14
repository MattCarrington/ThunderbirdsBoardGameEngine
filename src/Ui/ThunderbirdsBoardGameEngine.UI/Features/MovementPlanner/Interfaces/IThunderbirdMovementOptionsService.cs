using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Interfaces
{
    public interface IThunderbirdMovementOptionsService
    {
        IReadOnlyList<SelectionOptionViewModel> GetAllMobileVehicles();
    }
}