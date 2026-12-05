using NSubstitute;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Model;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.ReferenceData.Testing.Builders;
using ThunderbirdsBoardGameEngine.UI.Features.DisasterCards.Services;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.UnitTests.DisasterCards.Services
{
    public class RescuePlannerCardOptionsServiceTest
    {
        [Fact]
        public void GetFabCards_WhenCalled_ShouldReturnExpectedCards()
        {
            // Arrange
            var fabCardDefinitionCatalog = Substitute.For<IFabCardDefinitionCatalog>();
            var eventCardDefinitionCatalog = Substitute.For<IEventCardDefinitionCatalog>();

            // Setup mock behavior for GetByCode
            fabCardDefinitionCatalog.GetByCode(Arg.Any<CardCode>())
                .Returns(call => ReferenceDefinitionFactory.FabCard(
                    code: call.Arg<CardCode>(),
                    displayName: $"DisplayName for {call.Arg<CardCode>().Value}"));

            var service = new RescuePlannerCardOptionsService(fabCardDefinitionCatalog, eventCardDefinitionCatalog);

            // Act
            var result = service.GetFabCards();

            // Assert
            IReadOnlyList<CardModifierViewModel> expectedCards = new List<CardModifierViewModel>
            {
                new(KnownFabCardCodes.RemoteControlHoverCamera.Value, $"DisplayName for {KnownFabCardCodes.RemoteControlHoverCamera.Value}"),
                new(KnownFabCardCodes.PersonalHoverjet.Value, $"DisplayName for {KnownFabCardCodes.PersonalHoverjet.Value}"),
                new(KnownFabCardCodes.UnderwaterSealingUnit.Value, $"DisplayName for {KnownFabCardCodes.UnderwaterSealingUnit.Value}"),
                new(KnownFabCardCodes.AstronautSpacewalk.Value, $"DisplayName for {KnownFabCardCodes.AstronautSpacewalk.Value}")
            };

            Assert.Equal<CardModifierViewModel>(expectedCards, result);
        }

        [Fact]
        public void GetEventCards_WhenCalled_ShouldReturnExpectedCards()
        {
            // Arrange
            var fabCardDefinitionCatalog = Substitute.For<IFabCardDefinitionCatalog>();
            var eventCardDefinitionCatalog = Substitute.For<IEventCardDefinitionCatalog>();

            eventCardDefinitionCatalog.GetByCode(Arg.Any<CardCode>())
                .Returns(call => ReferenceDefinitionFactory.EventCard(
                    code: call.Arg<CardCode>(),
                    displayName: $"DisplayName for {call.Arg<CardCode>().Value}"));

            var service = new RescuePlannerCardOptionsService(fabCardDefinitionCatalog, eventCardDefinitionCatalog);

            // Act
            var result = service.GetEventCards();

            // Assert
            var expectedCards = new List<CardModifierViewModel>
            {
                new(KnownEventCardCodes.TheHoodInterferes.Value, $"DisplayName for {KnownEventCardCodes.TheHoodInterferes.Value}"),
                new(KnownEventCardCodes.TheHoodsHypnoticEyes.Value, $"DisplayName for {KnownEventCardCodes.TheHoodsHypnoticEyes.Value}")
            };

            Assert.Equal<CardModifierViewModel>(expectedCards, result);
        }
    }
}
