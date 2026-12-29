using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;

namespace ThunderbirdsBoardGameEngine.GameState.Domain.Setup.V3
{
    public sealed class StandardGameSetupFactory
    {
        public const string SetupVersion = "standard-v3";

        public Game Create(
            Guid id,
            DateTimeOffset createdAtUtc,
            IReadOnlyList<CharacterCode> turnOrder,
            IReadOnlyList<PodVehicleCode> podVehicleCodes)
        {
            if (!podVehicleCodes.Contains(KnownPodVehicleCodes.Mole))
            {
                throw new ArgumentException("The standard V3 pod roster must include the Mole.");
            }

            var machines = ThunderbirdMachineStartingLocations.GetStartingLocations();
            var characters = CharacterStartingPositions.GetStartingPositions();

            if (turnOrder.Contains(KnownCharacterCodes.John))
            {
                machines[KnownThunderbirdCodes.Thunderbird3] = KnownLocationCodes.GeoStationaryOrbit;
            }

            var podVehicles = new Dictionary<PodVehicleCode, PodVehicleState>();

            foreach (var podVehicle in podVehicleCodes)
            {
                podVehicles.Add(podVehicle, PodVehicleState.Blueprint(podVehicle));
            }

            var game = Game.Create(
                id,
                createdAtUtc,
                SetupVersion,
                machines,
                characters,
                turnOrder,
                podVehicles);

            game.ConstructPodVehicle(KnownPodVehicleCodes.Mole);

            return game;
        }
    }
}
