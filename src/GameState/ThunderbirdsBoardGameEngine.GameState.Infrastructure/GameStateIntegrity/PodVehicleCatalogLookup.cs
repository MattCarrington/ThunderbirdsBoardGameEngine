using ThunderbirdsBoardGameEngine.GameState.Application.CreateGame;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;

namespace ThunderbirdsBoardGameEngine.GameState.Infrastructure.GameStateIntegrity
{
    internal class PodVehicleCatalogLookup : IPodVehicleCatalogLookup
    {
        private readonly IPodVehicleDefinitionCatalog _podVehicleDefinitionCatalog;

        public PodVehicleCatalogLookup(IPodVehicleDefinitionCatalog podVehicleDefinitionCatalog)
        {
            _podVehicleDefinitionCatalog = podVehicleDefinitionCatalog;
        }

        public IReadOnlyList<PodVehicleCode> GetAllPodVehicleCodes()
        {
            return _podVehicleDefinitionCatalog.GetAll()
                .Select(podVehicleDefinition => podVehicleDefinition.Code)
                .ToList();
        }
    }
}
