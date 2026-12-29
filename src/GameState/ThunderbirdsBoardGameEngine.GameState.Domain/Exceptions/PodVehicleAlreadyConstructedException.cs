using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;

namespace ThunderbirdsBoardGameEngine.GameState.Domain.Exceptions
{
    public sealed class PodVehicleAlreadyConstructedException : Exception
    {
        private PodVehicleAlreadyConstructedException(string message)
            : base(message)
        {
        }

        public static PodVehicleAlreadyConstructedException Create(PodVehicleCode podVehicle)
        {
            return new PodVehicleAlreadyConstructedException($"Pod vehicle '{podVehicle.Value}' is already constructed.");
        }
    }
}
