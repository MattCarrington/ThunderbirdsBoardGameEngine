using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;

namespace ThunderbirdsBoardGameEngine.GameState.Application.CreateGame
{
    public interface IPodVehicleCatalogLookup
    {
        IReadOnlyList<PodVehicleCode> GetAllPodVehicleCodes();
    }
}
