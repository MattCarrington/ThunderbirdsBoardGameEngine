using Bunit;
using System.Globalization;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.CalculateRescueTarget.V1;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Components;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.ComponentTests.Features.RescuePlanner.Components
{
    public class DisasterCardDetailTests : BunitContext
    {
        [Fact]
        public void ShouldRenderDisasterCardDetails()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("fire", "Fire", 1, "Land", "North America");

            // Act
            var cut = Render<DisasterCardDetails>(parameters => parameters.Add(p => p.Card, disasterCard));

            // Assert
            Assert.Contains("Fire", cut.Markup);
            Assert.Contains("Difficulty", cut.Markup);
            Assert.Contains("Rescue Type", cut.Markup);
            Assert.Contains("Location", cut.Markup);
        }

        [Fact]
        public void ShouldRenderBonusConditions()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("flood", "Flood", 2, "Water", "Europe");

            // Act
            var cut = Render<DisasterCardDetails>(parameters => parameters.Add(p => p.Card, disasterCard));

            // Assert
            Assert.Contains("Extra points for quick response", cut.Markup);
        }

        [Fact]
        public void ShouldRenderRewards()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("earthquake", "Earthquake", 3, "Land", "Asia");

            // Act
            var cut = Render<DisasterCardDetails>(parameters => parameters.Add(p => p.Card, disasterCard));

            // Assert
            Assert.Contains("Reward 1", cut.Markup);
            Assert.Contains("Reward 2", cut.Markup);
        }

        [Fact]
        public void ShouldNotifyParentOnBonusSelected()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("storm", "Storm", 4, "Air", "Australia");

            BonusConditionChanged? changed = null;

            var cut = Render<DisasterCardDetails>(parameters => parameters
                .Add(p => p.Card, disasterCard)
                .Add(p => p.SelectedBonusKeys, new HashSet<string>())
                .Add(p => p.BonusChanged, value => changed = value));

            // Act
            cut.Find("[data-bonus-key='extra-points']").Change(true);

            // Assert
            Assert.Equal(new BonusConditionChanged("extra-points", true), changed);
        }

        [Fact]
        public void ShouldNotifyParentOnCharacterChanged()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("tsunami", "Tsunami", 5, "Water", "Japan");

            var characters = CreateSampleCharacters();

            string? selectedCharacterCode = null;

            var cut = Render<DisasterCardDetails>(parameters => parameters
                .Add(p => p.Card, disasterCard)
                .Add(p => p.SelectedCharacterCode, null)
                .Add(p => p.SelectedCharacterCodeChanged, value => selectedCharacterCode = value)
                .Add(p => p.Characters, characters));

            // Act
            cut.Find("#characterSelect").Change("character-2");

            // Assert
            Assert.Equal("character-2", selectedCharacterCode);
        }

        [Fact]
        public void ShouldNotifyParentOnCalculateClicked()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("volcano", "Volcano", 6, "Land", "South America");

            bool calculateClicked = false;

            var cut = Render<DisasterCardDetails>(parameters => parameters
                .Add(p => p.Card, disasterCard)
                .Add(p => p.CalculateClicked, () => calculateClicked = true));

            // Act
            cut.Find("[data-testid='calculate-button']").Click();

            // Assert
            Assert.True(calculateClicked);
        }

        [Fact]
        public void CalculateButtonShouldBeDisabledWhenIsCalculationDisabledIsTrue()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("hurricane", "Hurricane", 7, "Air", "Caribbean");

            var cut = Render<DisasterCardDetails>(parameters => parameters
                .Add(p => p.Card, disasterCard)
                .Add(p => p.IsCalculationDisabled, true));

            // Act
            var button = cut.Find("[data-testid='calculate-button']");

            // Assert
            Assert.True(button.HasAttribute("disabled"));
        }

        [Fact]
        public void DisplaysCalculationResultWhenCalculationResultIsNotNull()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("blizzard", "Blizzard", 8, "Air", "Canada");

            var calculationResult = new CalculateRescueTargetResponseViewModel(
                TargetNumber: 42,
                TotalBonus: 5,
                AppliedDisasterBonuses:
                [
                    new(
                        SourceType: "Disaster",
                        DisplayName: "Extra Points",
                        BonusAmount: 3)
                ],
                SuccessProbability: .2017);

            var cut = Render<DisasterCardDetails>(parameters => parameters
                .Add(p => p.Card, disasterCard)
                .Add(p => p.CalculationResult, calculationResult));

            // Act
            var result = cut.Find("[data-testid='rescue-calculation-result']");

            // Assert
            var modifierRow = Assert.Single(result.QuerySelectorAll("[data-testid='bonus-table'] tbody tr"));
            var cells = modifierRow.QuerySelectorAll("td").Select(cell => cell.TextContent.Trim()).ToArray();
            Assert.Equal(new[] { "Disaster", "Extra Points", "+3" }, cells);
        }

        [Theory]
        [InlineData(0.0, "0%")]
        [InlineData(1.0, "100%")]
        [InlineData(1.0 / 36, "2.778%")]
        [InlineData(0.2017, "20.17%")]
        public void DisplaysSuccessProbabilityAsFormattedPercentage(double probability, string expected)
        {
            var originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
                var disasterCard = CreateDisasterCardViewModel("blizzard", "Blizzard", 8, "Air", "Canada");
                var calculationResult = new CalculateRescueTargetResponseViewModel(
                    TargetNumber: 8,
                    TotalBonus: 0,
                    AppliedDisasterBonuses: [],
                    SuccessProbability: probability);

                var cut = Render<DisasterCardDetails>(parameters => parameters
                    .Add(p => p.Card, disasterCard)
                    .Add(p => p.CalculationResult, calculationResult));

                var result = cut.Find("[data-testid='rescue-calculation-result']");
                Assert.Contains(result.QuerySelectorAll("p"),
                    paragraph => paragraph.TextContent.Trim() == $"Success Probability: {expected}");
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        [Fact]
        public void DoesNotDisplayCalculationResultWhenCalculationResultIsNull()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("blizzard", "Blizzard", 8, "Air", "Canada");
            var cut = Render<DisasterCardDetails>(parameters => parameters
                .Add(p => p.Card, disasterCard)
                .Add(p => p.CalculationResult, null));

            // Act
            var resultElements = cut.FindAll("[data-testid='rescue-calculation-result']");

            // Assert
            Assert.Empty(resultElements);
        }

        [Fact]
        public void DisplaysCalculationFailedMessageWhenCalculationFailedIsTrue()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("blizzard", "Blizzard", 8, "Air", "Canada");

            var cut = Render<DisasterCardDetails>(parameters => parameters
                .Add(p => p.Card, disasterCard)
                .Add(p => p.CalculationFailed, true));

            // Act
            var failedMessageElements = cut.FindAll("[data-testid='rescue-calculation-error']");

            // Assert
            Assert.NotEmpty(failedMessageElements);
        }

        [Fact]
        public void RendersBonusTableWhenBonusesPresentInCalculationResult()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("blizzard", "Blizzard", 8, "Air", "Canada");

            var calculationResult = new CalculateRescueTargetResponseViewModel(
                TargetNumber: 42,
                TotalBonus: 5,
                AppliedDisasterBonuses:
                [
                    new(
                        SourceType: "Disaster",
                        DisplayName: "extra-points",
                        BonusAmount: 3)
                ],
                SuccessProbability: 0.818);

            var cut = Render<DisasterCardDetails>(parameters => parameters
                .Add(p => p.Card, disasterCard)
                .Add(p => p.CalculationResult, calculationResult));

            // Act
            var bonusTableElements = cut.FindAll("[data-testid='bonus-table']");

            // Assert
            Assert.NotEmpty(bonusTableElements);
        }

        [Fact]
        public void DoesNotRenderBonusTableWhenNoBonusesInCalculationResult()
        {
            // Arrange
            var disasterCard = CreateDisasterCardViewModel("blizzard", "Blizzard", 8, "Air", "Canada");
            var calculationResult = new CalculateRescueTargetResponseViewModel(
                TargetNumber: 42,
                TotalBonus: 5,
                AppliedDisasterBonuses: [],
                SuccessProbability: 0.2017);
            var cut = Render<DisasterCardDetails>(parameters => parameters
                .Add(p => p.Card, disasterCard)
                .Add(p => p.CalculationResult, calculationResult));

            // Act
            var bonusTableElements = cut.FindAll("[data-testid='bonus-table']");

            // Assert
            Assert.Empty(bonusTableElements);
        }

        private static DisasterCardViewModel CreateDisasterCardViewModel(string code, string displayName, int difficultyNumber, string rescueType, string location)
        {
            return new DisasterCardViewModel(
                Code: code,
                DisplayName: displayName,
                DifficultyNumber: difficultyNumber,
                RescueType: rescueType,
                Location: location,
                BonusConditions: [
                    new BonusConditionViewModel(Description: "Extra points for quick response", Key: "extra-points")
                ],
                Rewards: [
                    new RewardViewModel(Description: "Reward 1"),
                    new RewardViewModel(Description: "Reward 2")
                ]
            );
        }

        private static IReadOnlyList<SelectionOptionViewModel> CreateSampleCharacters()
        {
            return
            [
                new(Key: "character-1", DisplayName: "Character 1"),
                new(Key: "character-2", DisplayName: "Character 2"),
                new(Key: "character-3", DisplayName: "Character 3")
            ];
        }
    }
}
