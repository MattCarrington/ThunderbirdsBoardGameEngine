using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.ReferenceLibrary
{
    public partial class EventCardLibraryPage
    {
        [Inject]
        public IEventCardService EventCardService { get; set; } = null!;

        private IReadOnlyList<ReferenceCardViewModel> _cards = Array.Empty<ReferenceCardViewModel>();

        private ReferenceCardViewModel? _selectedCard;

        private IReadOnlyList<SelectionOptionViewModel> _tiles = Array.Empty<SelectionOptionViewModel>();

        protected override void OnInitialized()
        {
            _cards = EventCardService.GetAll();
            _selectedCard = _cards.FirstOrDefault();
            _tiles = _cards.Select(c => new SelectionOptionViewModel(c.Code, c.DisplayName)).ToList();
        }

        private void OnCardSelected(string code)
        {
            _selectedCard = _cards.First(card => card.Code == code);
        }
    }
}
