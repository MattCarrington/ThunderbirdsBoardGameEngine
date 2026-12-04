using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.ReferenceLibrary
{
    public partial class FabCardLibraryPage
    {
        [Inject]
        public IFabCardService FabCardService { get; set; } = null!;

        private IReadOnlyList<ReferenceCardViewModel> _cards = Array.Empty<ReferenceCardViewModel>();

        private ReferenceCardViewModel? _selectedCard;

        protected override void OnInitialized()
        {
            _cards = FabCardService.GetAll();
            _selectedCard = _cards.FirstOrDefault();
        }
    }
}
