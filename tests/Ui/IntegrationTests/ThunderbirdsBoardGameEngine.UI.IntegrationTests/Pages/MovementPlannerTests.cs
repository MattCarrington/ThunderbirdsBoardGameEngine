using Bunit;
using Microsoft.Extensions.Configuration;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime;
using ThunderbirdsBoardGameEngine.Rules.Client.Extensions;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.V1.Movement.AccessibleLocations;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.V1.Movement.ValidateMovement;
using ThunderbirdsBoardGameEngine.Rules.WireMock;
using ThunderbirdsBoardGameEngine.Rules.WireMock.Stubs.V1;
using ThunderbirdsBoardGameEngine.TestUtils.WireMock.xUnit.Fixtures;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.IntegrationTests.Pages
{
    [Collection("WireMock")]
    public class MovementPlannerTests : BunitContext
    {
        private const string StartLocationSelector = "#startLocation";
        private const string DestinationLocationSelector = "#destination";
        private const string ValidateMovementButtonSelector = "[data-testid='calculate-button']";

        private readonly MovementStub _movementStub;

        public MovementPlannerTests(WireMockFixture wireMockFixture)
        {
            var host = wireMockFixture.Host;
            host.Reset();

            _movementStub = host.MovementStub();
            _movementStub.RegisterMissingHeaderGuard();
            _movementStub.RegisterIncorrectHeaderGuard();

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "RulesClient:BaseAddress", host.Url }
                })
                .Build();

            Services.AddReferenceData();
            Services.AddRulesClients(configuration);
            Services.AddUiServices();
        }

        [Fact]
        public void LoadsThunderbirdsFromReferenceData()
        {
            // Arrange

            // Act
            var cut = Render<MovementPlannerPage>();

            // Assert
            var cardOptions = cut
                .FindAll("ul[aria-label='Thunderbirds'] button")
                .Select(o => o.TextContent.Trim())
                .ToList();

            Assert.Equal(5, cardOptions.Count);
        }

        [Fact]
        public void LoadsMovementLocationsWhenThunderbirdSelected()
        {
            // Arrange
            var response = new AccessibleLocationsResponseDto
            {
                AccessibleLocations =
                [
                    "europe",
                    "north-atlantic",
                    "africa",
                    "asia",
                    "indian-ocean",
                    "australia",
                    "north-pacific",
                    "south-pacific",
                    "north-america",
                    "south-america",
                    "south-atlantic"
                ]
            };

            _movementStub.RegisterGetAccessibleLocationsSuccess(response);

            // Act
            var cut = Render<MovementPlannerPage>();

            // Assert
            cut.WaitForAssertion(() =>
            {
                var locationOptions = cut
                    .FindAll("#startLocation option")
                    .Select(o => o.TextContent.Trim())
                    .ToList();

                Assert.Equal(
                    response.AccessibleLocations.Count + 1,
                    locationOptions.Count);

                Assert.Contains("Europe", locationOptions);
                Assert.Contains("Indian Ocean", locationOptions);
            },
            timeout: TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void DisplaysValidationSuccessMovementResultWhenSuccessResponseIsValid()
        {
            // Arrange
            var response = new ValidateMovementResponseDto
            {
                IsValid = true,
                ActionPointCost = 1,
                SpacesTravelled = 1,
                ThunderbirdTopSpeed = 1,
                EffectiveTopSpeed = 1,
                Route = ["europe", "asia"],
                Messages = []
            };

            _movementStub.RegisterValidateMovementSuccess(response);

            var cut = Render<MovementPlannerPage>();

            cut.Find(StartLocationSelector).Change("asia");
            cut.Find(DestinationLocationSelector).Change("europe");

            // Act
            cut.Find(ValidateMovementButtonSelector).Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                var result = cut.Find("[data-testid='validation-success']");
                Assert.Contains(response.ActionPointCost.ToString(), result.TextContent);
                Assert.Contains(response.SpacesTravelled.ToString(), result.TextContent);

                Assert.Empty(cut.FindAll("[data-testid='validation-failure']"));    // No invalid route message
                Assert.Empty(cut.FindAll("[data-testid='validation-error']"));  // No error message
            },
            timeout: TimeSpan.FromSeconds(5));  // Increased timeout for WireMock HTTP call
        }

        [Fact]
        public void DisplaysValidationFailureMovementResultWhenSuccessResponseIsInvalid()
        {
            // Arrange
            var response = new ValidateMovementResponseDto
            {
                IsValid = false,
                ActionPointCost = 0,
                SpacesTravelled = 0,
                ThunderbirdTopSpeed = 0,
                EffectiveTopSpeed = 0,
                Route = [],
                Messages = ["No route found between asia and europe for thunderbird-3"]
            };

            _movementStub.RegisterValidateMovementSuccess(response);

            var cut = Render<MovementPlannerPage>();

            cut.Find(StartLocationSelector).Change("asia");
            cut.Find(DestinationLocationSelector).Change("europe");

            // Act
            cut.Find(ValidateMovementButtonSelector).Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                var result = cut.Find("[data-testid='validation-failure']");
                Assert.Contains(response.Messages.First(), result.TextContent);

                Assert.Empty(cut.FindAll("[data-testid='validation-success']"));    // No success message
                Assert.Empty(cut.FindAll("[data-testid='validation-error']"));  // No error message
            },
            timeout: TimeSpan.FromSeconds(5));  // Increased timeout for WireMock HTTP call
        }

        [Fact]
        public void DisplaysValidationErrorWhenResponseIsError()
        {
            // Arrange
            _movementStub.RegisterValidateMovementError();

            var cut = Render<MovementPlannerPage>();

            cut.Find(StartLocationSelector).Change("asia");
            cut.Find(DestinationLocationSelector).Change("europe");

            // Act
            cut.Find(ValidateMovementButtonSelector).Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                var result = cut.Find("[data-testid='validation-error']");
                Assert.Contains("There was an error validating the movement. Please check the inputs and try again.", result.TextContent);

                Assert.Empty(cut.FindAll("[data-testid='validation-success']"));    // No success message
                Assert.Empty(cut.FindAll("[data-testid='validation-failure']"));  // No invalid route message
            },
            timeout: TimeSpan.FromSeconds(5));  // Increased timeout for WireMock HTTP call
        }
    }
}
