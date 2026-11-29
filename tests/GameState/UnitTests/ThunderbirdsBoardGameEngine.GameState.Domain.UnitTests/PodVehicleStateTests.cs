using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;
using Xunit;

namespace ThunderbirdsBoardGameEngine.GameState.Domain.UnitTests
{
    public class PodVehicleStateTests
    {
        private readonly PodVehicleCode PodVehicleCode = new("pod-vehicle-1");

        [Fact]
        public void Blueprint_CreatesPodVehicleStateWithCorrectCode()
        {
            // Arrange            

            // Act
            var podVehicleState = PodVehicleState.Blueprint(PodVehicleCode);

            // Assert
            Assert.Equal(PodVehicleCode, podVehicleState.PodVehicleCode);
            Assert.False(podVehicleState.IsConstructed);
            Assert.Null(podVehicleState.CurrentLocation);
        }

        [Fact]
        public void Construct_WhenNotConstructed_ConstructsPodVehicle()
        {
            // Arrange
            var podVehicleState = PodVehicleState.Blueprint(PodVehicleCode);

            // Act
            podVehicleState.Construct();

            // Assert
            Assert.True(podVehicleState.IsConstructed);
            Assert.Equal(KnownLocationCodes.SouthPacific, podVehicleState.CurrentLocation);
        }

        [Fact]
        public void Construct_WhenAlreadyConstructed_ThrowsInvalidOperationException()
        {
            // Arrange
            var podVehicleState = PodVehicleState.Blueprint(PodVehicleCode);
            podVehicleState.Construct();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => podVehicleState.Construct());
        }
    }
}
