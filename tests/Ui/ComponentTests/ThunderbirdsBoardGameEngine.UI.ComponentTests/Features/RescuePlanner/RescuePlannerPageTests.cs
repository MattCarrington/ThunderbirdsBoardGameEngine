using Bunit;
using NSubstitute;
using ThunderbirdsBoardGameEngine.UI.ComponentTests.Fixtures;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Components;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.ComponentTests.Features.RescuePlanner
{
    public class RescuePlannerPageTests : BunitContext
    {
        private const string DisasterTilesSelector = "ul[aria-label='Disaster cards'] button";
        private const string CharacterSelector = "#characterSelect";
        private const string CalculateButtonSelector = "[data-testid='calculate-button']";
        private const string RescueCalculationResultSelector = "[data-testid='rescue-calculation-result']";
        private const string RescueCalculationErrorSelector = "[data-testid='rescue-calculation-error']";
        private const string BonusCheckboxSelector = "[data-testid='bonus-checkbox']";
        private const string FabCheckboxSelector = "[data-testid='fab-checkbox']";
        private const string EventCheckboxSelector = "[data-testid='event-checkbox']";

        [Fact]
        public void ShouldDisplayNoCardsAvailableMessageWhenNoDisasterCardsAreReturned()
        {
            // Arrange
            var context = new RescuePlannerPageTestContext(this);

            context.DisasterCardService.GetAll().Returns([]);

            // Act
            var component = Render<RescuePlannerPage>();

            // Assert
            var noCardsMessage = component.Find("p");
            Assert.Equal("No Disaster cards are available.", noCardsMessage.TextContent.Trim());
        }

        [Fact]
        public void ShouldRenderDisasterCardTilesOnInitialLoad()
        {
            // Arrange
            var context = CreateTestContext();

            // Act
            var component = Render<RescuePlannerPage>();

            // Assert
            var disasterCardTiles = component.FindAll(DisasterTilesSelector);

            Assert.Equal(3, disasterCardTiles.Count);
        }

        [Fact]
        public void ShouldRenderDisasterCardDetailsWhenDisasterCardIsSelected()
        {
            // Arrange
            var context = CreateTestContext();

            // Act
            var component = Render<RescuePlannerPage>();

            var disasterCardTiles = component.FindAll(DisasterTilesSelector);
            disasterCardTiles[1].Click();

            // Assert
            var disasterCardDetails = component.FindComponent<DisasterCardDetails>();
            Assert.NotNull(disasterCardDetails);
            Assert.Contains("Disaster Card 2", disasterCardDetails.Markup);
            Assert.Contains("Bonus 3", disasterCardDetails.Markup);
            Assert.Contains("Reward 3", disasterCardDetails.Markup);
        }

        [Fact]
        public void CallsRescueClientServiceWhenCalculateClicked()
        {
            // Arrange
            var context = CreateTestContext();

            var cut = Render<RescuePlannerPage>();

            cut.Find(CharacterSelector).Change("C1");

            // Act
            cut.Find(CalculateButtonSelector).Click();

            // Assert
            context.RescueClientService.Received(1).CalculateRescueTargetAsync(
                disasterCardCode: Arg.Is<string>(x => x == "DC1"),
                presentBonusKeys: Arg.Any<IReadOnlyCollection<string>>(),
                performingCharacterKey: Arg.Is<string>(x => x == "C1"),
                playedFabCardKeys: Arg.Any<IReadOnlyCollection<string>>(),
                activeEventCardKeys: Arg.Any<IReadOnlyCollection<string>>());
        }

        [Fact]
        public void CalculateButtonIsDisabledWhenNoCharacterSelected()
        {
            // Arrange
            var context = CreateTestContext();

            // Act
            var cut = Render<RescuePlannerPage>();

            // Assert
            var validateButton = cut.Find(CalculateButtonSelector);
            Assert.True(validateButton.HasAttribute("disabled"));
        }

        [Fact]
        public void DisplaysTargetNumberAndTotalBonusWhenCalculationSucceeds()
        {
            // Arrange
            var context = CreateTestContext();

            var response = CreateRescueCalculationResponse();

            SetupRescueClientService(context, response);

            var cut = Render<RescuePlannerPage>();

            cut.Find(CharacterSelector).Change("C1");

            // Act
            cut.Find(CalculateButtonSelector).Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                cut.Find(RescueCalculationResultSelector);
            });
        }

        [Fact]
        public void DisplaysErrorMessageWhenCalculationFails()
        {
            // Arrange
            var context = CreateTestContext();

            SetupRescueClientService(context, null); // Simulate failure

            var cut = Render<RescuePlannerPage>();

            cut.Find(CharacterSelector).Change("C1");

            // Act
            cut.Find(CalculateButtonSelector).Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                cut.Find(RescueCalculationErrorSelector);
            });
        }

        [Fact]
        public void ClearsCalculatedResultWhenDisasterCardChanges()
        {
            // Arrange
            var context = CreateTestContext();

            var response = CreateRescueCalculationResponse();

            SetupRescueClientService(context, response);

            var cut = Render<RescuePlannerPage>();

            cut.Find(CharacterSelector).Change("C1");

            cut.Find(CalculateButtonSelector).Click();

            cut.WaitForAssertion(() =>
            {
                cut.Find(RescueCalculationResultSelector);
            });

            // Act
            var tiles = cut.FindAll(DisasterTilesSelector);
            tiles[2].Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                Assert.Throws<ElementNotFoundException>(() => cut.Find(RescueCalculationResultSelector));
                Assert.Throws<ElementNotFoundException>(() => cut.Find(RescueCalculationErrorSelector));
            });
        }

        [Fact]
        public void ClearsCalculatedResultWhenCharacterChanges()
        {
            // Arrange
            var context = CreateTestContext();

            var response = CreateRescueCalculationResponse();

            SetupRescueClientService(context, response);

            var cut = Render<RescuePlannerPage>();

            cut.Find(CharacterSelector).Change("C1");

            cut.Find(CalculateButtonSelector).Click();

            cut.WaitForAssertion(() =>
            {
                cut.Find(RescueCalculationResultSelector);
            });

            // Act
            cut.Find(CharacterSelector).Change("C2");

            // Assert
            cut.WaitForAssertion(() =>
            {
                Assert.Throws<ElementNotFoundException>(() => cut.Find(RescueCalculationResultSelector));
                Assert.Throws<ElementNotFoundException>(() => cut.Find(RescueCalculationErrorSelector));
            });
        }

        [Fact]
        public void ClearsCalculatedResultWhenBonusToggled()
        {
            // Arrange
            var context = CreateTestContext();

            var response = CreateRescueCalculationResponse();

            SetupRescueClientService(context, response);

            var cut = Render<RescuePlannerPage>();

            cut.Find(CharacterSelector).Change("C1");

            cut.Find(CalculateButtonSelector).Click();

            cut.WaitForAssertion(() =>
            {
                cut.Find(RescueCalculationResultSelector);
            });

            // Act
            var bonusCheckbox = cut
                .FindAll(BonusCheckboxSelector)
                .Single(cb => cb.GetAttribute("data-bonus-key") == "bonus2");

            bonusCheckbox.Change(true);

            // Assert
            cut.WaitForAssertion(() =>
            {
                Assert.Throws<ElementNotFoundException>(() => cut.Find(RescueCalculationResultSelector));
                Assert.Throws<ElementNotFoundException>(() => cut.Find(RescueCalculationErrorSelector));
            });
        }

        [Fact]
        public void ClearsCalculatedResultWhenFabCardToggled()
        {
            // Arrange
            var context = CreateTestContext();

            var response = CreateRescueCalculationResponse();

            SetupRescueClientService(context, response);

            var cut = Render<RescuePlannerPage>();

            cut.Find(CharacterSelector).Change("C1");

            cut.Find(CalculateButtonSelector).Click();

            cut.WaitForAssertion(() =>
            {
                cut.Find(RescueCalculationResultSelector);
            });

            // Act
            var fabCheckbox = cut.FindAll(FabCheckboxSelector)
                .First();
            fabCheckbox.Change(true);

            // Assert
            cut.WaitForAssertion(() =>
            {
                Assert.Throws<ElementNotFoundException>(() => cut.Find(RescueCalculationResultSelector));
                Assert.Throws<ElementNotFoundException>(() => cut.Find(RescueCalculationErrorSelector));
            });
        }

        [Fact]
        public void ClearsCalculatedResultWhenEventCardToggled()
        {
            // Arrange
            var context = CreateTestContext();

            var response = CreateRescueCalculationResponse();

            SetupRescueClientService(context, response);

            var cut = Render<RescuePlannerPage>();

            cut.Find(CharacterSelector).Change("C1");

            cut.Find(CalculateButtonSelector).Click();

            cut.WaitForAssertion(() =>
            {
                cut.Find(RescueCalculationResultSelector);
            });

            // Act
            var eventCheckbox = cut
                .FindAll(EventCheckboxSelector)
                .First();
            eventCheckbox.Change(true);

            // Assert
            cut.WaitForAssertion(() =>
            {
                Assert.Throws<ElementNotFoundException>(() => cut.Find(RescueCalculationResultSelector));
                Assert.Throws<ElementNotFoundException>(() => cut.Find(RescueCalculationErrorSelector));
            });
        }

        [Fact]
        public async Task ShowsPlainNamesWhenServiceReturnsNull()
        {
            // Arrange
            var context = CreateTestContext();

            context.RescueClientService.GetFabCardBonusAsync(Arg.Any<string>()).Returns((FabCardBonusViewModel?)null);

            // Act
            var cut = Render<RescuePlannerPage>();

            Assert.Equal("F.A.B. Card 1", cut.Find("label[for='fabcard-fab1']").TextContent.Trim());
            Assert.Equal("F.A.B. Card 2", cut.Find("label[for='fabcard-fab2']").TextContent.Trim());

            await cut.FindAll(DisasterTilesSelector)[1].ClickAsync();

            // Assert
            Assert.Equal("F.A.B. Card 1", cut.Find("label[for='fabcard-fab1']").TextContent.Trim());
            Assert.Equal("F.A.B. Card 2", cut.Find("label[for='fabcard-fab2']").TextContent.Trim());
        }

        [Fact]
        public async Task DisplaysFabCardBonusOnAppropriateFabCardWhenDifferentDisasterCardSelectedAsync()
        {
            // Arrange
            var context = CreateTestContext();

            var fabCardBonus1 = new FabCardBonusViewModel("fab1", 3);
            var fabCardBonus2 = new FabCardBonusViewModel("fab2", 5);

            var disasterCards = CreateDisasterCards();

            var oldFabCodeBonus = new TaskCompletionSource<FabCardBonusViewModel?>(
                TaskCreationOptions.RunContinuationsAsynchronously);

            context.RescueClientService.GetFabCardBonusAsync("DC2").Returns(oldFabCodeBonus.Task);
            context.RescueClientService.GetFabCardBonusAsync("DC3").Returns(fabCardBonus2);

            var cut = Render<RescuePlannerPage>();

            var changeTask = cut.FindAll(DisasterTilesSelector)[1].ClickAsync();

            // Act
            await cut.FindAll(DisasterTilesSelector)[2].ClickAsync();

            oldFabCodeBonus.SetResult(fabCardBonus1);

            await changeTask;

            // Assert
            Assert.Equal("F.A.B. Card 1 (+0)", cut.Find("label[for='fabcard-fab1']").TextContent.Trim());
            Assert.Equal("F.A.B. Card 2 (+5)", cut.Find("label[for='fabcard-fab2']").TextContent.Trim());
        }

        [Fact]
        public void ClearsSelectedDisasterBonusesWhenDisasterCardChanges()
        {
            // Arrange
            var context = CreateTestContext();

            var cut = Render<RescuePlannerPage>();

            cut.FindAll(DisasterTilesSelector)[0].Click();

            var bonusCheckbox = cut.FindAll(BonusCheckboxSelector)
                .Single(cb => cb.GetAttribute("data-bonus-key") == "bonus1");
            bonusCheckbox.Change(true);

            var updatedBonusCheckbox = cut.FindAll(BonusCheckboxSelector)
                .Single(cb => cb.GetAttribute("data-bonus-key") == "bonus1");
            Assert.True(updatedBonusCheckbox.HasAttribute("checked"));

            // Act
            cut.FindAll(DisasterTilesSelector)[1].Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                var newBonusCheckbox = cut.FindAll(BonusCheckboxSelector)
                    .Single(cb => cb.GetAttribute("data-bonus-key") == "bonus1");
                Assert.False(newBonusCheckbox.HasAttribute("checked"));
            });
        }

        [Fact]
        public void ClearsSelectedFabCardsWhenDisasterCardChanges()
        {
            // Arrange
            var context = CreateTestContext();

            var cut = Render<RescuePlannerPage>();

            cut.FindAll(DisasterTilesSelector)[0].Click();

            var fabCheckbox = cut.FindAll(FabCheckboxSelector)[0];
            fabCheckbox.Change(true);

            var updatedFabCheckbox = cut.FindAll(FabCheckboxSelector)[0];
            Assert.True(updatedFabCheckbox.HasAttribute("checked"));

            // Act
            cut.FindAll(DisasterTilesSelector)[1].Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                var newFabCheckbox = cut.FindAll(FabCheckboxSelector)[0];
                Assert.False(newFabCheckbox.HasAttribute("checked"));
            });
        }

        [Fact]
        public void EventCardRemainsSelectedWhenDisasterCardChanges()
        {
            // Arrange
            var context = CreateTestContext();

            var cut = Render<RescuePlannerPage>();

            cut.FindAll(DisasterTilesSelector)[0].Click();

            var eventCheckbox = cut.FindAll(EventCheckboxSelector)[0];
            eventCheckbox.Change(true);

            var updatedEventCheckbox = cut.FindAll(EventCheckboxSelector)[0];
            Assert.True(updatedEventCheckbox.HasAttribute("checked"));

            // Act
            cut.FindAll(DisasterTilesSelector)[1].Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                var newEventCheckbox = cut.FindAll(EventCheckboxSelector)[0];
                Assert.True(newEventCheckbox.HasAttribute("checked"));
            });
        }

        private RescuePlannerPageTestContext CreateTestContext()
        {
            var context = new RescuePlannerPageTestContext(this);

            var disasterCards = CreateDisasterCards();

            context.DisasterCardService.GetAll()
                .Returns(disasterCards
                    .Select(d => new DisasterCardSummaryViewModel(
                        d.Code,
                        d.DisplayName))
                .ToList());

            context.DisasterCardService.GetByCode(Arg.Is("DC1")).Returns(disasterCards[0]);
            context.DisasterCardService.GetByCode(Arg.Is("DC2")).Returns(disasterCards[1]);
            context.DisasterCardService.GetByCode(Arg.Is("DC3")).Returns(disasterCards[2]);

            context.CharacterService.GetAll().Returns(CreateCharacters());
            context.RescueCalculationModifierService.GetFabCards().Returns(CreateFabCardModifiers());
            context.RescueCalculationModifierService.GetEventCards().Returns(CreateEventCardModifiers());

            return context;
        }

        private static void SetupRescueClientService(RescuePlannerPageTestContext context, CalculateRescueTargetResponseViewModel? response)
        {
            context.RescueClientService.CalculateRescueTargetAsync(
                    Arg.Any<string>(),
                    Arg.Any<IReadOnlyCollection<string>>(),
                    Arg.Any<string>(),
                    Arg.Any<IReadOnlyCollection<string>>(),
                    Arg.Any<IReadOnlyCollection<string>>())
                .Returns(response);
        }

        private static CalculateRescueTargetResponseViewModel CreateRescueCalculationResponse()
        {
            return new CalculateRescueTargetResponseViewModel(
                TargetNumber: 10,
                TotalBonus: 5,
                AppliedDisasterBonuses:
                [
                    new(
                        SourceType: "Disaster",
                        DisplayName: "extra-points",
                        BonusAmount: 3)
                ],
                SuccessProbability: 0.2019);
        }

        private static IReadOnlyList<DisasterCardViewModel> CreateDisasterCards()
        {
            return
            [
                new(
                    Code: "DC1",
                    DisplayName: "Disaster Card 1",
                    DifficultyNumber: 1,
                    Location: "Location 1",
                    RescueType: "Type 1",
                    BonusConditions:
                    [
                        new BonusConditionViewModel(
                            Description: "Bonus 1",
                            Key: "bonus1"),
                        new BonusConditionViewModel(
                            Description: "Bonus 2",
                            Key: "bonus2")],
                    Rewards:
                    [
                        new RewardViewModel(
                            Description: "Reward 1"),
                        new RewardViewModel(
                            Description: "Reward 2")
                    ]),
                new(
                    Code: "DC2",
                    DisplayName: "Disaster Card 2",
                    DifficultyNumber: 2,
                    Location: "Location 2",
                    RescueType: "Type 2",
                    BonusConditions:
                    [
                        new BonusConditionViewModel(
                            Description: "Bonus 3",
                            Key: "bonus3"),
                        new BonusConditionViewModel(
                            Description: "Bonus 1",
                            Key: "bonus1"),
                        new BonusConditionViewModel(
                            Description: "Bonus 4",
                            Key: "bonus4")
                    ],
                    Rewards:
                    [
                        new RewardViewModel(
                            Description: "Reward 3"),
                    ]),
                new(
                    Code: "DC3",
                    DisplayName: "Disaster Card 3",
                    DifficultyNumber: 3,
                    Location: "Location 3",
                    RescueType: "Type 3",
                    BonusConditions:
                    [
                        new BonusConditionViewModel(
                            Description: "Bonus 5",
                            Key: "bonus5"),
                        new BonusConditionViewModel(
                            Description: "Bonus 6",
                            Key: "bonus6"),

                        new BonusConditionViewModel(
                            Description: "Bonus 2",
                            Key: "bonus2")],
                    Rewards:
                    [
                        new RewardViewModel(
                            Description: "Reward 1"),
                        new RewardViewModel(
                            Description: "Reward 3")
                    ])
            ];
        }

        private static IReadOnlyList<SelectionOptionViewModel> CreateCharacters()
        {
            return
            [
                new(Key: "C1", DisplayName: "Character 1"),
                new(Key: "C2", DisplayName: "Character 2")
            ];
        }

        private static IReadOnlyCollection<CardModifierViewModel> CreateFabCardModifiers()
        {
            return
            [
                new(Key: "fab1", DisplayName: "F.A.B. Card 1"),
                new(Key: "fab2", DisplayName: "F.A.B. Card 2")
            ];
        }

        private static IReadOnlyCollection<CardModifierViewModel> CreateEventCardModifiers()
        {
            return
            [
                new(Key: "event1", DisplayName: "Event Card 1"),
                new(Key: "event2", DisplayName: "Event Card 2")
            ];
        }
    }
}
