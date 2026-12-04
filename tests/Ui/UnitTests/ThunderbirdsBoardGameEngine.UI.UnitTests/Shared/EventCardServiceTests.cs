using NSubstitute;
using System.Collections.Immutable;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.ReferenceData.Testing.Builders;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Services;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.UnitTests.Shared
{
    public class EventCardServiceTests
    {
        [Fact]
        public void GetAll_WhenCalled_MapsCatalogCardsIncludingOptionalInstructionalText()
        {
            // Arrange
            var eventCard1 = ReferenceDefinitionFactory.EventCard(
                code: new CardCode("FAB001"),
                displayName: "Fab Card 1",
                effectDescription: "Effect 1",
                instructionalText: "Instruction 1"
            );

            var eventCard2 = ReferenceDefinitionFactory.EventCard(
                code: new CardCode("FAB002"),
                displayName: "Fab Card 2",
                effectDescription: "Effect 2"
            );

            var catalog = Substitute.For<IEventCardDefinitionCatalog>();
            catalog.GetAll().Returns(new[] { eventCard1, eventCard2 }.ToImmutableArray());

            var service = new EventCardService(catalog);

            // Act
            var result = service.GetAll();

            // Assert
            Assert.Equal(2, result.Count);

            var sampleCard1 = result[0];
            Assert.Equal(eventCard1.Code.Value, sampleCard1.Code);
            Assert.Equal(eventCard1.DisplayName, sampleCard1.DisplayName);
            Assert.Equal(eventCard1.EffectDescription, sampleCard1.EffectDescription);
            Assert.Equal(eventCard1.InstructionalText, sampleCard1.InstructionalText);

            var sampleCard2 = result[1];
            Assert.Equal(eventCard2.Code.Value, sampleCard2.Code);
            Assert.Equal(eventCard2.DisplayName, sampleCard2.DisplayName);
            Assert.Equal(eventCard2.EffectDescription, sampleCard2.EffectDescription);
            Assert.Null(sampleCard2.InstructionalText);
        }

        [Fact]
        public void GetAll_WhenCatalogEmpty_ReturnsEmptyList()
        {
            // Arrange
            var catalog = Substitute.For<IEventCardDefinitionCatalog>();
            catalog.GetAll().Returns([]);

            var service = new EventCardService(catalog);

            // Act
            var result = service.GetAll();

            // Assert
            Assert.Empty(result);

            catalog.Received(1).GetAll();
        }
    }
}
