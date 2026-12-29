using ThunderbirdsBoardGameEngine.GameState.Domain.Exceptions;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;

namespace ThunderbirdsBoardGameEngine.GameState.Domain
{
    public sealed class PodVehicleState
    {
        public PodVehicleCode PodVehicleCode { get; private set; }

        public bool IsConstructed => CurrentLocation.HasValue;

        public LocationCode? CurrentLocation { get; private set; }

        private PodVehicleState(PodVehicleCode podVehicleCode)
        {
            PodVehicleCode = podVehicleCode;
        }

        public static PodVehicleState Restore(PodVehicleCode podVehicleCode, LocationCode? currentLocation)
        {
            return new PodVehicleState(podVehicleCode)
            {
                CurrentLocation = currentLocation
            };
        }

        public static PodVehicleState Blueprint(PodVehicleCode podVehicleCode)
        {
            return new PodVehicleState(podVehicleCode);
        }

        internal void Construct()
        {
            if (IsConstructed)
            {
                throw PodVehicleAlreadyConstructedException.Create(PodVehicleCode);
            }

            CurrentLocation = KnownLocationCodes.SouthPacific;
        }

        internal PodVehicleState Copy()
        {
            return new PodVehicleState(PodVehicleCode)
            {
                CurrentLocation = CurrentLocation
            };
        }
    }
}
