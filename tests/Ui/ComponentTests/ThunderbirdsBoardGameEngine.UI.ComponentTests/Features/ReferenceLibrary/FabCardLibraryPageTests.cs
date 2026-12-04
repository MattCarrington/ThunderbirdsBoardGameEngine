using Bunit;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using ThunderbirdsBoardGameEngine.UI.Features.ReferenceLibrary;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.ComponentTests.Features.ReferenceLibrary
{
    public class FabCardLibraryPageTests : BunitContext
    {
        [Fact]
        public void DisplaysListOfCardsInCardSelector()
        {
            // Arrange
            var fabCards = CreateFabCards();

            var fabCardService = RegisterFabCardService(fabCards);

            // Act
            var cut = Render<FabCardLibraryPage>();

            // Assert
            var buttons = cut.FindAll("ul[aria-label='F.A.B. cards'] button");

            Assert.Equal(fabCards.Count, buttons.Count);

            for (int i = 0; i < buttons.Count; i++)
            {
                Assert.Contains(fabCards[i].DisplayName, buttons[i].TextContent.Trim());
            }
        }

        [Fact]
        public void SelectsFirstCardOnLoad()
        {
            // Arrange
            var fabCards = CreateFabCards();

            var fabCardService = RegisterFabCardService(fabCards);

            // Act
            var cut = Render<FabCardLibraryPage>();

            // Assert
            var buttons = cut.FindAll("ul[aria-label='F.A.B. cards'] button");

            Assert.Equal("true", buttons[0].GetAttribute("aria-pressed"));

            for (int i = 1; i < buttons.Count; i++)
            {
                Assert.Equal("false", buttons[i].GetAttribute("aria-pressed"));
            }
        }

        [Fact]
        public void DisplaysSelectedCardDetails()
        {
            // Arrange
            var fabCards = CreateFabCards();

            var fabCardService = RegisterFabCardService(fabCards);

            // Act
            var cut = Render<FabCardLibraryPage>();

            // Assert
            var selectedCard = fabCards[0];

            var displayNameElement = cut.Find("h2");
            Assert.Equal(selectedCard.DisplayName, displayNameElement.TextContent.Trim());

            var effectDescriptionElement = cut.Find("p");
            Assert.Equal(selectedCard.EffectDescription, effectDescriptionElement.TextContent.Trim());

            var instructionalTextElement = cut.Find("article p em");
            Assert.Equal(selectedCard.InstructionalText, instructionalTextElement.TextContent.Trim());
        }

        [Fact]
        public void SelectsCardWithoutInstructionalTextWhenClicked()
        {
            // Arrange
            var fabCards = CreateFabCards();

            var fabCardService = RegisterFabCardService(fabCards);

            var cut = Render<FabCardLibraryPage>();

            var buttons = cut.FindAll("ul[aria-label='F.A.B. cards'] button");

            // Act
            buttons[1].Click();

            // Assert
            var selectedCard = fabCards[1];

            var displayNameElement = cut.Find("h2");
            Assert.Equal(selectedCard.DisplayName, displayNameElement.TextContent.Trim());

            var effectDescriptionElement = cut.Find("p");
            Assert.Equal(selectedCard.EffectDescription, effectDescriptionElement.TextContent.Trim());

            var instructionalTextElements = cut.FindAll("article p em");
            Assert.Empty(instructionalTextElements);

            var updatedButtons = cut.FindAll("ul[aria-label='F.A.B. cards'] button");
            Assert.Equal("false", updatedButtons[0].GetAttribute("aria-pressed"));
            Assert.Equal("true", updatedButtons[1].GetAttribute("aria-pressed"));

            fabCardService.Received(1).GetAll();
        }

        [Fact]
        public void DisplaysEmptyStateMessageWhenNoCardsAreAvailable()
        {
            // Arrange
            var fabCardService = RegisterFabCardService([]);

            // Act
            var cut = Render<FabCardLibraryPage>();

            // Assert
            var emptyStateElement = cut.Find("p");
            Assert.Equal("No F.A.B. cards are available.", emptyStateElement.TextContent.Trim());
        }

        private static List<ReferenceCardViewModel> CreateFabCards()
        {
            return
            [
                new(
                    Code: "fab-card-1",
                    DisplayName: "F.A.B. Card 1",
                    EffectDescription: "description 1",
                    InstructionalText: "instructions 1"),
                new(
                    Code: "fab-card-2",
                    DisplayName: "F.A.B. Card 2",
                    EffectDescription: "description 2",
                    InstructionalText: null),
                new(
                    Code: "fab-card-3",
                    DisplayName: "F.A.B. Card 3",
                    EffectDescription: "description 3",
                    InstructionalText: "instructions 3"),
                new(
                    Code: "fab-card-4",
                    DisplayName: "F.A.B. Card 4",
                    EffectDescription: "description 4",
                    InstructionalText: null)
            ];

        }

        private IFabCardService RegisterFabCardService(List<ReferenceCardViewModel> fabCards)
        {
            var fabCardService = Substitute.For<IFabCardService>();
            fabCardService.GetAll().Returns(fabCards);

            Services.AddSingleton(fabCardService);

            return fabCardService;
        }
    }
}
