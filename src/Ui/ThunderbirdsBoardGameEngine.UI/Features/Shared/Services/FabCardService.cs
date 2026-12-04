using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.Shared.Services
{
    public sealed class FabCardService : IFabCardService
    {
        private readonly IFabCardDefinitionCatalog _catalog;

        public FabCardService(IFabCardDefinitionCatalog catalog)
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
