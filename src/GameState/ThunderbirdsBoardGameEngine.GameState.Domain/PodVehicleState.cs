using ThunderbirdsBoardGameEngine.GameState.Domain.Exceptions;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;

namespace ThunderbirdsBoardGameEngine.GameState.Domain
{
    public sealed class PodVehicleState
    {
        public PodVehicleCode PodVehicleCode { get; private set; }

        public bool IsConstructed { get; private set; }

        public LocationCode? CurrentLocation { get; private set; }

        private PodVehicleState(PodVehicleCode podVehicleCode)
        {
            PodVehicleCode = podVehicleCode;
        }

        public static PodVehicleState Restore(PodVehicleCode podVehicleCode, bool isConstructed, LocationCode? currentLocation)
        {
            if (isConstructed && currentLocation == null)
            {
                throw new ArgumentException("Current location must be provided when the pod vehicle is constructed.");
            }
            if (!isConstructed && currentLocation != null)
            {
                throw new ArgumentException("Current location must be null when the pod vehicle is not constructed.");
            }

            return new PodVehicleState(podVehicleCode)
            {
                IsConstructed = isConstructed,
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

            IsConstructed = true;
            CurrentLocation = KnownLocationCodes.SouthPacific;
        }

        internal PodVehicleState Copy()
        {
            return new PodVehicleState(PodVehicleCode)
            {
                IsConstructed = IsConstructed,
                CurrentLocation = CurrentLocation
            };
        }
    }
}
