using NSubstitute;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.ReferenceData.Testing.Builders;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Services;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.UnitTests.MovementPlanner.Services
{
    public class MovementPlannerCardOptionsServiceTests
    {
        [Fact]
        public void GetSpeedModificationEventCards_WhenCalled_ReturnsExpectedEventCards()
        {
            // Arrange
            var service = CreateMovementPlannerCardOptionsService();

            // Act
            var result = service.GetSpeedModificationEventCards();

            // Assert
            var expectedCards = new List<CardModifierViewModel>
            {
                new(KnownEventCardCodes.AttackOfTheZombites.Value, $"DisplayName for {KnownEventCardCodes.AttackOfTheZombites.Value}"),
                new(KnownEventCardCodes.UsnSentinelMissileStrike.Value, $"DisplayName for {KnownEventCardCodes.UsnSentinelMissileStrike.Value}"),
                new(KnownEventCardCodes.RocketMalfunction.Value, $"DisplayName for {KnownEventCardCodes.RocketMalfunction.Value}")
            };

            Assert.Equal<CardModifierViewModel>(expectedCards, result);
        }

        [Fact]
        public void GetBlockedMovementEventCards_WhenCalled_ReturnsExpectedEventCards()
        {
            // Arrange
            var service = CreateMovementPlannerCardOptionsService();

            // Act
            var result = service.GetBlockedMovementEventCards();

            // Assert
            var expectedCards = new List<CardModifierViewModel>
            {
                new(KnownEventCardCodes.IcelandicVolcanoEruption.Value, $"DisplayName for {KnownEventCardCodes.IcelandicVolcanoEruption.Value}")
            };

            Assert.Equal<CardModifierViewModel>(expectedCards, result);
        }

        private static MovementPlannerCardOptionsService CreateMovementPlannerCardOptionsService()
        {
            var eventCardDefinitionCatalog = Substitute.For<IEventCardDefinitionCatalog>();
            eventCardDefinitionCatalog.GetByCode(Arg.Any<CardCode>())
                .Returns(call => ReferenceDefinitionFactory.EventCard(
                    code: call.Arg<CardCode>(),
                    displayName: $"DisplayName for {call.Arg<CardCode>().Value}"));

            return new MovementPlannerCardOptionsService(eventCardDefinitionCatalog);
        }
    }
}
