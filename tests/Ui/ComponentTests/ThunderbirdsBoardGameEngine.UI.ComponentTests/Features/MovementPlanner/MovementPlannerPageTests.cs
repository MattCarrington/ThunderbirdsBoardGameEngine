using Bunit;
using NSubstitute;
using ThunderbirdsBoardGameEngine.UI.ComponentTests.Fixtures;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Components;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Models;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.ComponentTests.Features.MovementPlanner
{
    public class MovementPlannerPageTests : BunitContext
    {
        private const string ThunderbirdTilesSelector = "ul[aria-label='Thunderbirds'] button";
        private const string StartLocationSelector = "#startLocation";
        private const string DestinationLocationSelector = "#destination";
        private const string ValidateMovementButtonSelector = "button[data-testid='calculate-button']";

        [Fact]
        public void DisplaysNoThunderbirdsMessageWhenNoThunderbirdsAvailable()
        {
            // Arrange
            var context = CreateTestContext();
            context.ThunderbirdService.GetAllMobileVehicles().Returns([]);

            // Act
            var cut = Render<MovementPlannerPage>();

            // Assert
            var noThunderbirdsMessage = cut.Find("p");
            Assert.Equal("No Thunderbirds are available.", noThunderbirdsMessage.TextContent.Trim());
        }

        [Fact]
        public void ShouldRenderThunderbirdTilesOnInitialLoad()
        {
            // Arrange
            var context = CreateTestContext();
            context.ThunderbirdService.GetAllMobileVehicles().Returns(CreateThunderbirdMovementOptions());

            // Act
            var cut = Render<MovementPlannerPage>();

            // Assert
            var ThunderbirdTiles = cut.FindAll(ThunderbirdTilesSelector);

            Assert.Equal(2, ThunderbirdTiles.Count);
        }

        [Fact]
        public void ShouldRenderSelectedThunderbird()
        {
            // Arrange
            var context = CreateTestContext();
            context.ThunderbirdService.GetAllMobileVehicles().Returns(CreateThunderbirdMovementOptions());

            // Act
            var cut = Render<MovementPlannerPage>();

            var thunderbirdTiles = cut.FindAll(ThunderbirdTilesSelector);
            thunderbirdTiles[1].Click();

            // Assert
            var details = cut.FindComponent<MovementPlannerDetails>();
            Assert.Contains("Thunderbird 2", details.Markup);

            context.MovementService.Received(1).GetAccessibleLocationsAsync(
                Arg.Is<string>(x => x == "TB2")
            );
        }

        [Fact]
        public void ValidationButtonIsDisabledWhenStartLocationNotSelected()
        {
            // Arrange
            var context = CreateTestContext();

            context.ThunderbirdService.GetAllMobileVehicles().Returns(CreateThunderbirdMovementOptions());
            context.MovementService.GetAccessibleLocationsAsync(Arg.Any<string>()).Returns(CreateMovementLocationOptions());

            var cut = Render<MovementPlannerPage>();

            // Act
            cut.Find(DestinationLocationSelector).Change("L1");

            // Assert
            var validateButton = cut.Find(ValidateMovementButtonSelector);
            Assert.True(validateButton.HasAttribute("disabled"));
        }

        [Fact]
        public void ValidationButtonIsDisabledWhenDestinationLocationNotSelected()
        {
            // Arrange
            var context = CreateTestContext();

            context.ThunderbirdService.GetAllMobileVehicles().Returns(CreateThunderbirdMovementOptions());
            context.MovementService.GetAccessibleLocationsAsync(Arg.Any<string>()).Returns(CreateMovementLocationOptions());

            var cut = Render<MovementPlannerPage>();

            // Act
            cut.Find(StartLocationSelector).Change("L1");

            // Assert
            var validateButton = cut.Find(ValidateMovementButtonSelector);
            Assert.True(validateButton.HasAttribute("disabled"));
        }

        [Fact]
        public void ValidationButtonIsEnabledWhenThunderbirdAndLocationsSelected()
        {
            // Arrange
            var context = CreateTestContext();

            context.ThunderbirdService.GetAllMobileVehicles().Returns(CreateThunderbirdMovementOptions());
            context.MovementService.GetAccessibleLocationsAsync(Arg.Any<string>()).Returns(CreateMovementLocationOptions());

            var cut = Render<MovementPlannerPage>();

            // Act
            cut.Find(StartLocationSelector).Change("L1");
            cut.Find(DestinationLocationSelector).Change("L2");

            // Assert
            Assert.False(cut.Find(ValidateMovementButtonSelector).HasAttribute("disabled"));
        }

        [Fact]
        public async Task DisplaysValidationResultWhenResponseIsSuccessfulAsync()
        {
            // Arrange
            var response = new MovementResultViewModel(
                IsValid: true,
                ActionPointCost: 2,
                SpacesTravelled: 3,
                TopSpeed: 150,
                Route: ["L1", "L3", "L2"],
                Messages: ["Movement Validated!"]);

            var context = CreateTestContext();

            context.MovementService.ValidateMovementAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<IReadOnlyList<string>>())
                .Returns(response);

            var cut = Render<MovementPlannerPage>();

            cut.Find(StartLocationSelector).Change("L1");
            cut.Find(DestinationLocationSelector).Change("L2");

            // Act
            cut.Find(ValidateMovementButtonSelector).Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                cut.Find("[data-testid='validation-success']");
            });

            await context.MovementService.Received(1).ValidateMovementAsync(
                Arg.Is<string>(x => x == "TB1"),
                Arg.Is<string>(x => x == "L1"),
                Arg.Is<string>(x => x == "L2"),
                Arg.Is<IReadOnlyList<string>>(x => x.Count == 0));
        }

        [Fact]
        public async Task DisplaysValidationFailedWhenResponseIsNullAsync()
        {
            // Arrange
            var context = CreateTestContext();

            context.MovementService.ValidateMovementAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<IReadOnlyList<string>>())
                .Returns((MovementResultViewModel?)null);

            var cut = Render<MovementPlannerPage>();

            cut.Find(StartLocationSelector).Change("L1");
            cut.Find(DestinationLocationSelector).Change("L2");

            // Act
            cut.Find(ValidateMovementButtonSelector).Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                cut.Find("[data-testid='validation-error']");
            });

            await context.MovementService.Received(1).ValidateMovementAsync(
                Arg.Is<string>(x => x == "TB1"),
                Arg.Is<string>(x => x == "L1"),
                Arg.Is<string>(x => x == "L2"),
                Arg.Is<IReadOnlyList<string>>(x => x.Count == 0));
        }

        [Fact]
        public void LocationsChangeWhenThunderbirdChanges()
        {
            // Arrange
            var context = CreateTestContext();
            context.ThunderbirdService.GetAllMobileVehicles().Returns(CreateThunderbirdMovementOptions());
            context.MovementService
                .GetAccessibleLocationsAsync("TB1")
                .Returns([
                    new SelectionOptionViewModel("indian-ocean", "Indian Ocean")
                ]);

            context.MovementService
                .GetAccessibleLocationsAsync("TB2")
                .Returns([
                    new SelectionOptionViewModel("the-sun", "The Sun")
                ]);

            var cut = Render<MovementPlannerPage>();

            // Act
            cut.WaitForAssertion(() =>
                Assert.Contains("Indian Ocean", cut.Markup));

            cut.Find(StartLocationSelector).Change("indian-ocean");

            var tiles = cut.FindAll(ThunderbirdTilesSelector);
            tiles[1].Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                Assert.Contains("The Sun", cut.Markup);
                Assert.DoesNotContain("Indian Ocean", cut.Markup);
            });
        }

        private MovementPageTestContext CreateTestContext()
        {
            var context = new MovementPageTestContext(this);

            context.ThunderbirdService.GetAllMobileVehicles().Returns(CreateThunderbirdMovementOptions());
            context.MovementService.GetAccessibleLocationsAsync(Arg.Any<string>()).Returns(CreateMovementLocationOptions());
            context.EventCardMovementService.GetSpeedModificationEventCards().Returns(CreateSpeedEventCardModifiers());

            return context;
        }

        private static IReadOnlyList<SelectionOptionViewModel> CreateThunderbirdMovementOptions()
        {
            return
            [
                new(Key: "TB1", DisplayName: "Thunderbird 1"),
                new(Key: "TB2", DisplayName: "Thunderbird 2"),
            ];
        }

        private static IReadOnlyList<SelectionOptionViewModel> CreateMovementLocationOptions()
        {
            return
            [
                new(Key: "L1", DisplayName: "Location 1"),
                new(Key: "L2", DisplayName: "Location 2"),
            ];
        }

        private static IReadOnlyList<CardModifierViewModel> CreateSpeedEventCardModifiers()
        {
            return
            [
                new(Key: "EC1", DisplayName: "Event Card 1"),
                new(Key: "EC2", DisplayName: "Event Card 2"),
            ];
        }
    }
}
