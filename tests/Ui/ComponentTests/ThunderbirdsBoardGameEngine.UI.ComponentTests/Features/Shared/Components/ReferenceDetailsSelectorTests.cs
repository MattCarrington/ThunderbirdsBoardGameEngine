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
                .Add(p => p.SelectedCardCode, cards[0].Key)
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
                .Add(p => p.SelectedCardCode, cards[2].Key)
            );

            // Assert
            var buttons = cut.FindAll("button");
            Assert.Equal("false", buttons[0].GetAttribute("aria-pressed"));
            Assert.Equal("false", buttons[1].GetAttribute("aria-pressed"));
            Assert.Equal("true", buttons[2].GetAttribute("aria-pressed"));
            Assert.Equal("false", buttons[3].GetAttribute("aria-pressed"));
        }

        [Fact]
        public void ReportsClickedCardCodeThroughSelectedCardCodeChanged()
        {
            // Arrange
            var cards = CreateReferenceCards();

            string? selectedCardCode = null;

            // Act
            var cut = Render<ReferenceCardSelector>(parameters => parameters
                .Add(p => p.Cards, cards)
                .Add(p => p.SelectedCardCode, cards[0].Key)
                .Add(p => p.SelectedCardCodeChanged, EventCallback.Factory.Create<string>(this, code => selectedCardCode = code))
            );

            cut.FindAll("button")[2].Click();

            // Assert
            Assert.Equal(cards[2].Key, selectedCardCode);
        }

        private static List<SelectionOptionViewModel> CreateReferenceCards()
        {
            return
            [
                new("card-1", "Card 1"),
                new("card-2", "Card 2"),
                new("card-3", "Card 3"),
                new("card-4", "Card 4")
            ];
        }
    }
}
