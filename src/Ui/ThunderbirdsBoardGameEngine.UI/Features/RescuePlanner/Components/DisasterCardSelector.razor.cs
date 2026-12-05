using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Components
{
    public partial class DisasterCardSelector
    {
        [Parameter, EditorRequired]
        public IReadOnlyList<DisasterCardSummaryViewModel> DisasterCards { get; set; } = [];

        [Parameter]
        public string? SelectedDisasterCardCode { get; set; }

        [Parameter]
        public EventCallback<string?> SelectedDisasterCardCodeChanged { get; set; }

        private Task OnChanged(ChangeEventArgs e)
        {
            var value = e.Value?.ToString();

            return SelectedDisasterCardCodeChanged.InvokeAsync(
                string.IsNullOrWhiteSpace(value) ? null : value);
        }
    }
}
