using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Components
{
    public partial class RewardList
    {
        [Parameter]
        public IReadOnlyList<RewardViewModel> Rewards { get; set; } = [];
    }
}
