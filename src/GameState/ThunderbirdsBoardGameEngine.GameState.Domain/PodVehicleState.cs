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

        public static PodVehicleState Blueprint(PodVehicleCode podVehicleCode)
        {
            return new PodVehicleState(podVehicleCode);
        }

        internal void Construct()
        {
            if (IsConstructed)
            {
                throw new InvalidOperationException($"Pod vehicle {PodVehicleCode} is already constructed.");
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
