using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.Shared.Components
{
    public partial class ReferenceCardSelector
    {
        [Parameter]
        public IReadOnlyList<SelectionOptionViewModel> Cards { get; set; } = Array.Empty<SelectionOptionViewModel>();

        [Parameter]
        public string? SelectedCardCode { get; set; }

        [Parameter]
        public EventCallback<string> SelectedCardCodeChanged { get; set; }

        [Parameter]
        public string Label { get; set; } = string.Empty;
    }
}
