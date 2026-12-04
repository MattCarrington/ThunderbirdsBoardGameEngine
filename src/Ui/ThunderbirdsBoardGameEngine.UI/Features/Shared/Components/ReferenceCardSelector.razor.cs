using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.Shared.Components
{
    public partial class ReferenceCardSelector
    {
        [Parameter]
        public IReadOnlyList<ReferenceCardViewModel> Cards { get; set; } = Array.Empty<ReferenceCardViewModel>();

        [Parameter]
        public ReferenceCardViewModel? SelectedCard { get; set; }

        [Parameter]
        public EventCallback<ReferenceCardViewModel?> SelectedCardChanged { get; set; }

        [Parameter]
        public string Label { get; set; } = string.Empty;
    }
}
