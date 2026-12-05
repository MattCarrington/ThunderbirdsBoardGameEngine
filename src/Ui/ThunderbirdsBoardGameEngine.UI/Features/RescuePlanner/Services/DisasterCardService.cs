using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Mappers;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Services
{
    public class DisasterCardService : IDisasterCardService
    {
        private readonly IDisasterDefinitionCatalog _catalog;
        private readonly DisasterCardMapper _mapper;

        public DisasterCardService(IDisasterDefinitionCatalog catalog, DisasterCardMapper mapper)
        {
            _catalog = catalog;
            _mapper = mapper;
        }

        public DisasterCardViewModel GetByCode(string code)
        {
            var disaster = _catalog.GetByCode(new CardCode(code));

            return _mapper.Map(disaster);
        }

        public IReadOnlyList<DisasterCardSummaryViewModel> GetAll()
        {
            var disasters = _catalog.GetAll();

            var summaries = disasters.Select(d => new DisasterCardSummaryViewModel(d.Code.Value, d.DisplayName)).ToList();

            return summaries.OrderBy(c => c.DisplayName ?? string.Empty, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }
}
