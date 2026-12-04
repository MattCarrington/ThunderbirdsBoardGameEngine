using Bunit;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Components;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.ComponentTests.Features.Shared.Components
{
    public class ReferenceCardDetailsTests : BunitContext
    {
        [Fact]
        public void RendersTitleEffectAndItalicInstructions()
        {
            // Arrange
            var referenceCard = new ReferenceCardViewModel("card-1", "Card Title", "the description of the card", "some instructional text to render");

            // Act
            var cut = Render<ReferenceCardDetails>(parameters => parameters
                .Add(p => p.Card, referenceCard)
            );

            // Assert
            var displayNameElement = cut.Find("h2");
            Assert.Equal(referenceCard.DisplayName, displayNameElement.TextContent.Trim());

            var effectDescriptionElement = cut.Find("p");
            Assert.Equal(referenceCard.EffectDescription, effectDescriptionElement.TextContent.Trim());

            var instructionalTextElement = cut.Find("article p em");
            Assert.Equal(referenceCard.InstructionalText, instructionalTextElement.TextContent.Trim());
        }

        [Fact]
        public void OmitsInstructionsParagraphWhenTextIsNull()
        {
            // Arrange
            var referenceCard = new ReferenceCardViewModel("card-1", "Card Title", "the description of the card", null);

            // Act
            var cut = Render<ReferenceCardDetails>(parameters => parameters
                .Add(p => p.Card, referenceCard)
            );

            // Assert
            var displayNameElement = cut.Find("h2");
            Assert.Equal(referenceCard.DisplayName, displayNameElement.TextContent.Trim());

            var effectDescriptionElement = Assert.Single(cut.FindAll("article p"));
            Assert.Equal(referenceCard.EffectDescription, effectDescriptionElement.TextContent.Trim());
        }
    }
}
