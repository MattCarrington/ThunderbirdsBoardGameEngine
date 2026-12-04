using Bunit;
using Microsoft.AspNetCore.Components;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Components;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.ComponentTests.Features.Shared.Components
{
    public class ReferenceDetailsSelectorTests : BunitContext
    {
        [Fact]
        public void RendersCardTitlesInDeckOrder()
        {
            // Arrange
            var cards = CreateReferenceCards();

            // Act
            var cut = Render<ReferenceCardSelector>(parameters => parameters
                .Add(p => p.Cards, cards)
                .Add(p => p.SelectedCard, cards[0])
            );

            // Assert
            var expectedTitles = cards.Select(card => card.DisplayName).ToArray();
            var actualTitles = cut.FindAll("ul button")
                .Select(button => button.TextContent.Trim())
                .ToArray();

            Assert.Equal(expectedTitles, actualTitles);
        }

        [Fact]
        public void MarksOnlyTheSelectedCardAsPressed()
        {
            // Arrange
            var cards = CreateReferenceCards();

            // Act
            var cut = Render<ReferenceCardSelector>(parameters => parameters
                .Add(p => p.Cards, cards)
                .Add(p => p.SelectedCard, cards[2])
            );

            // Assert
            var buttons = cut.FindAll("button");
            Assert.Equal("false", buttons[0].GetAttribute("aria-pressed"));
            Assert.Equal("false", buttons[1].GetAttribute("aria-pressed"));
            Assert.Equal("true", buttons[2].GetAttribute("aria-pressed"));
            Assert.Equal("false", buttons[3].GetAttribute("aria-pressed"));
        }

        [Fact]
        public void ReportsClickedCardThroughSelectedCardChanged()
        {
            // Arrange
            var cards = CreateReferenceCards();

            ReferenceCardViewModel? selectedCard = null;

            // Act
            var cut = Render<ReferenceCardSelector>(parameters => parameters
                .Add(p => p.Cards, cards)
                .Add(p => p.SelectedCard, cards[0])
                .Add(p => p.SelectedCardChanged, EventCallback.Factory.Create<ReferenceCardViewModel?>(this, card => selectedCard = card))
            );

            cut.FindAll("button")[2].Click();

            // Assert
            Assert.Equal(cards[2], selectedCard);
        }

        private static List<ReferenceCardViewModel> CreateReferenceCards()
        {
            return
            [
                new("card-1", "Card 1", "Description 1", "some instruction"),
                new("card-2", "Card 2", "Description 2", null),
                new("card-3", "Card 3", "Description 3", "some instruction"),
                new("card-4", "Card 4", "Description 4", null)
            ];
        }
    }
}
