using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Models;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Components
{
    public partial class MovementPlannerDetails
    {
        [Parameter, EditorRequired]
        public string ThunderbirdName { get; set; } = string.Empty;

        [Parameter, EditorRequired]
        public IReadOnlyList<SelectionOptionViewModel> Locations { get; set; } = [];

        [Parameter]
        public string? StartLocationCode { get; set; }

        [Parameter]
        public EventCallback<string?> StartLocationChanged { get; set; }

        [Parameter]
        public string? DestinationCode { get; set; }

        [Parameter]
        public EventCallback<string?> DestinationChanged { get; set; }

        [Parameter, EditorRequired]
        public IReadOnlyList<CardModifierViewModel> EventCards { get; set; } = [];

        [Parameter, EditorRequired]
        public IReadOnlySet<string> SelectedEventCards { get; set; } = new HashSet<string>();

        [Parameter]
        public EventCallback<EventCardChanged> EventCardChanged { get; set; }

        [Parameter]
        public bool IsValidationDisabled { get; set; }

        [Parameter]
        public EventCallback ValidateClicked { get; set; }

        [Parameter]
        public MovementResultViewModel? ValidationResult { get; set; }

        [Parameter]
        public bool ValidationFailed { get; set; }
    }
}
