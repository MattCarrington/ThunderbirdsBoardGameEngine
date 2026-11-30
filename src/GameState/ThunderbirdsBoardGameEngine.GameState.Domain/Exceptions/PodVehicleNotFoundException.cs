using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;

namespace ThunderbirdsBoardGameEngine.GameState.Domain.Exceptions
{
    public sealed class PodVehicleNotFoundException : Exception
    {
        private PodVehicleNotFoundException(string message)
            : base(message)
        {
        }

        public static PodVehicleNotFoundException Create(PodVehicleCode podVehicle)
        {
            return new PodVehicleNotFoundException($"Pod vehicle '{podVehicle.Value}' not found.");
        }
    }
}
