using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.Shared.Services
{
    public sealed class EventCardService : IEventCardService
    {
        private readonly IEventCardDefinitionCatalog _catalog;

        public EventCardService(IEventCardDefinitionCatalog catalog)
        {
            _catalog = catalog;
        }

        public IReadOnlyList<ReferenceCardViewModel> GetAll()
        {
            return _catalog.GetAll()
                .Select(c => new ReferenceCardViewModel(
                    c.Code.Value,
                    c.DisplayName,
                    c.EffectDescription,
                    c.InstructionalText))
                .OrderBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
