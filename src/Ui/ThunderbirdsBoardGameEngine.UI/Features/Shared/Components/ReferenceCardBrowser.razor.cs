using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.Shared.Components
{
    public partial class ReferenceCardBrowser
    {
        [Parameter]
        public IReadOnlyList<ReferenceCardViewModel> Cards { get; set; } = Array.Empty<ReferenceCardViewModel>();

        [Parameter]
        public ReferenceCardViewModel? SelectedCard { get; set; }

        [Parameter]
        public EventCallback<ReferenceCardViewModel?> SelectedCardChanged { get; set; }
    }
}
