using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;

namespace ThunderbirdsBoardGameEngine.GameState.Application.CreateGame
{
    public interface IPodVehicleLookup
    {
        IReadOnlyList<PodVehicleCode> GetAllPodVehicleCodes();
    }
}
