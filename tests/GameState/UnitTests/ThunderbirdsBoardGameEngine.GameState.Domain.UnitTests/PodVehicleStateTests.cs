using ThunderbirdsBoardGameEngine.GameState.Domain.Exceptions;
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
        public void Construct_WhenAlreadyConstructed_ThrowsPodVehicleAlreadyConstructedException()
        {
            // Arrange
            var podVehicleState = PodVehicleState.Blueprint(PodVehicleCode);
            podVehicleState.Construct();

            // Act & Assert
            Assert.Throws<PodVehicleAlreadyConstructedException>(() => podVehicleState.Construct());
        }

        [Fact]
        public void Copy_WhenCalled_CreatesNewInstanceWithSameProperties()
        {
            // Arrange
            var podVehicleState = PodVehicleState.Blueprint(PodVehicleCode);

            podVehicleState.Construct();

            // Act
            var result = podVehicleState.Copy();

            // Assert
            Assert.Equal(podVehicleState.PodVehicleCode, result.PodVehicleCode);
            Assert.Equal(podVehicleState.IsConstructed, result.IsConstructed);
            Assert.Equal(podVehicleState.CurrentLocation, result.CurrentLocation);
            Assert.NotSame(podVehicleState, result);
        }

        [Fact]
        public void Copy_WhenCalledOnUnconstructedPodVehicle_CreatesNewInstanceWithSameProperties()
        {
            // Arrange
            var podVehicleState = PodVehicleState.Blueprint(PodVehicleCode);

            // Act
            var result = podVehicleState.Copy();

            // Assert
            Assert.Equal(podVehicleState.PodVehicleCode, result.PodVehicleCode);
            Assert.Equal(podVehicleState.IsConstructed, result.IsConstructed);
            Assert.Equal(podVehicleState.CurrentLocation, result.CurrentLocation);
            Assert.NotSame(podVehicleState, result);
        }

        [Fact]
        public void Construct_WhenCalledOnUnconstructedPodVehicle_OriginalUnchangedWhenCopyConstructed()
        {
            // Arrange
            var podVehicleState = PodVehicleState.Blueprint(PodVehicleCode);

            // Act
            var result = podVehicleState.Copy();

            result.Construct();

            // Assert
            Assert.False(podVehicleState.IsConstructed);
            Assert.Null(podVehicleState.CurrentLocation);
            Assert.True(result.IsConstructed);
            Assert.Equal(KnownLocationCodes.SouthPacific, result.CurrentLocation);
        }

        [Fact]
        public void Restore_WhenConstructedWithLocation_CreatesPodVehicleStateWithCorrectProperties()
        {
            // Arrange
            var currentLocation = KnownLocationCodes.Europe;

            // Act
            var podVehicleState = PodVehicleState.Restore(
                podVehicleCode: PodVehicleCode,
                isConstructed: true,
                currentLocation: currentLocation);

            // Assert
            Assert.Equal(PodVehicleCode, podVehicleState.PodVehicleCode);
            Assert.True(podVehicleState.IsConstructed);
            Assert.Equal(currentLocation, podVehicleState.CurrentLocation);
        }

        [Fact]
        public void Restore_WhenNotConstructedWithNullLocation_CreatesPodVehicleStateWithCorrectProperties()
        {
            // Arrange

            // Act
            var podVehicleState = PodVehicleState.Restore(
                podVehicleCode: PodVehicleCode,
                isConstructed: false,
                currentLocation: null);

            // Assert
            Assert.Equal(PodVehicleCode, podVehicleState.PodVehicleCode);
            Assert.False(podVehicleState.IsConstructed);
            Assert.Null(podVehicleState.CurrentLocation);
        }

        [Fact]
        public void Restore_WhenConstructedWithNullLocation_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.Throws<ArgumentException>(() => PodVehicleState.Restore(
                podVehicleCode: PodVehicleCode,
                isConstructed: true,
                currentLocation: null));
        }

        [Fact]
        public void Restore_WhenNotConstructedWithNonNullLocation_ThrowsArgumentException()
        {
            // Arrange

            // Act & Assert
            Assert.Throws<ArgumentException>(() => PodVehicleState.Restore(
                podVehicleCode: PodVehicleCode,
                isConstructed: false,
                currentLocation: KnownLocationCodes.Europe));
        }
    }
}
