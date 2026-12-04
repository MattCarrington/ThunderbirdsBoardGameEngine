using Bunit;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using ThunderbirdsBoardGameEngine.UI.Features.ReferenceLibrary;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.ComponentTests.Features.ReferenceLibrary
{
    public class EventCardLibraryPageTests : BunitContext
    {
        [Fact]
        public void SelectsFirstCardOnLoad()
        {
            // Arrange
            var eventCards = CreateEventCards();

            var eventCardService = RegisterEventCardService(eventCards);

            // Act
            var cut = Render<EventCardLibraryPage>();

            // Assert
            var buttons = cut.FindAll("ul[aria-label='Event cards'] button");

            Assert.Equal("true", buttons[0].GetAttribute("aria-pressed"));

            for (int i = 1; i < buttons.Count; i++)
            {
                Assert.Equal("false", buttons[i].GetAttribute("aria-pressed"));
            }
        }

        [Fact]
        public void SelectsCardWhenClicked()
        {
            // Arrange
            var eventCards = CreateEventCards();

            var eventCardService = RegisterEventCardService(eventCards);

            var cut = Render<EventCardLibraryPage>();

            var buttons = cut.FindAll("ul[aria-label='Event cards'] button");

            // Act
            buttons[1].Click();

            // Assert
            var selectedCard = eventCards[1];

            var displayNameElement = cut.Find("h2");
            Assert.Equal(selectedCard.DisplayName, displayNameElement.TextContent.Trim());

            var effectDescriptionElement = cut.Find("p");
            Assert.Equal(selectedCard.EffectDescription, effectDescriptionElement.TextContent.Trim());

            var instructionalTextElements = cut.FindAll("article p em");
            Assert.Empty(instructionalTextElements);

            var updatedButtons = cut.FindAll("ul[aria-label='Event cards'] button");
            Assert.Equal("false", updatedButtons[0].GetAttribute("aria-pressed"));
            Assert.Equal("true", updatedButtons[1].GetAttribute("aria-pressed"));

            eventCardService.Received(1).GetAll();
        }

        [Fact]
        public void DisplaysEmptyStateMessageWhenNoCardsAreAvailable()
        {
            // Arrange
            var eventCardService = RegisterEventCardService([]);

            // Act
            var cut = Render<EventCardLibraryPage>();

            // Assert
            var emptyStateElement = cut.Find("p");
            Assert.Equal("No Event cards are available.", emptyStateElement.TextContent.Trim());
        }

        private static List<ReferenceCardViewModel> CreateEventCards()
        {
            return
            [
                new(
                    Code: "event-card-1",
                    DisplayName: "Event Card 1",
                    EffectDescription: "description 1",
                    InstructionalText: "instructions 1"),
                new(
                    Code: "event-card-2",
                    DisplayName: "Event Card 2",
                    EffectDescription: "description 2",
                    InstructionalText: null),
                new(
                    Code: "event-card-3",
                    DisplayName: "Event Card 3",
                    EffectDescription: "description 3",
                    InstructionalText: "instructions 3"),
                new(
                    Code: "event-card-4",
                    DisplayName: "Event Card 4",
                    EffectDescription: "description 4",
                    InstructionalText: null)
            ];

        }

        private IEventCardService RegisterEventCardService(List<ReferenceCardViewModel> eventCards)
        {
            var eventCardService = Substitute.For<IEventCardService>();
            eventCardService.GetAll().Returns(eventCards);

            Services.AddSingleton(eventCardService);

            return eventCardService;
        }
    }
}
