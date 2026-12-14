using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Models;

namespace ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Components
{
    public partial class MovementResultDetail
    {
        [Parameter]
        public MovementResultViewModel MovementResult { get; set; } = null!;
    }
}
