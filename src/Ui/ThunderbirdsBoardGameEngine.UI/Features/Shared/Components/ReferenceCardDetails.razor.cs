using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.Shared.Components
{
    public partial class ReferenceCardDetails
    {
        [Parameter]
        public ReferenceCardViewModel Card { get; set; } = null!;
    }
}
