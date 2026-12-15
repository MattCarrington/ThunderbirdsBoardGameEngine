using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Models;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Interfaces
{
    public interface IMovementClientService
    {
        Task<MovementResultViewModel?> ValidateMovementAsync(string thunderbirdCode, string startLocationCode, string destinationLocationCode, IReadOnlyList<string> eventCards);

        Task<IReadOnlyList<SelectionOptionViewModel>> GetAccessibleLocationsAsync(string thunderbirdCode);
    }
}