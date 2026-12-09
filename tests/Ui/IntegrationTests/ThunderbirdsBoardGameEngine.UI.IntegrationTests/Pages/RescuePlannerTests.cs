using Bunit;
using Microsoft.Extensions.Configuration;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime;
using ThunderbirdsBoardGameEngine.Rules.Client.Extensions;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Rescue.CalculateRescueTarget.V1;
using ThunderbirdsBoardGameEngine.Rules.WireMock;
using ThunderbirdsBoardGameEngine.TestUtils.WireMock.xUnit.Fixtures;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner;
using ThunderbirdsBoardGameEngine.WireMock.Hosting;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.IntegrationTests.Pages
{
    [Collection("WireMock")]
    public class RescuePlannerTests : BunitContext
    {
        private readonly WireMockHost _host;

        private const string DisasterTilesSelector = "ul[aria-label='Disaster cards'] button";
        private const string CharacterSelector = "#characterSelect";
        private const string CalculateButtonSelector = "[data-testid='calculate-button']";
        private const string RescueCalculationResultSelector = "[data-testid='rescue-calculation-result']";
        private const string RescueCalculationErrorSelector = "[data-testid='rescue-calculation-error']";

        public RescuePlannerTests(WireMockFixture fixture)
        {
            _host = fixture.Host;
            _host.Reset();

            // Only rescue uses HTTP now
            _host.RescueStub().RegisterMissingHeaderGuard();
            _host.RescueStub().RegisterIncorrectHeaderGuard();

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "RulesClient:BaseAddress", _host.Url }
                })
                .Build();

            Services.AddReferenceData();
            Services.AddRulesClients(configuration);
            Services.AddUiServices();
        }

        [Fact]
        public void Calculate_WhenSuccess_DisplaysResult()
        {
            // Arrange
            var rescueResult = new CalculateRescueTargetResponseDto
            {
                TargetNumber = 10,
                TotalBonus = 5,
                AppliedDisasterBonuses = [],
                SuccessProbability = 0.7122026
            };

            _host.RescueStub().RegisterCalculateRescueTargetSuccess(rescueResult);

            // Act
            var cut = Render<RescuePlannerPage>();

            // Select character
            cut.Find(CharacterSelector).Change("gordon");

            // Ensure calculate button is enabled
            cut.WaitForAssertion(() =>
                Assert.False(cut.Find(CalculateButtonSelector).HasAttribute("disabled")));

            // Click calculate
            cut.Find(CalculateButtonSelector).Click();

            // Assert – result appears (with increased timeout)
            cut.WaitForAssertion(() =>
            {
                // First check that we're not in loading state anymore
                var button = cut.Find(CalculateButtonSelector);
                Assert.False(button.HasAttribute("disabled"), "Button should not be disabled after calculation completes");

                // Then check for the result
                var result = cut.Find(RescueCalculationResultSelector);
                Assert.Contains(rescueResult.TargetNumber.ToString(), result.TextContent);
                Assert.Contains(rescueResult.TotalBonus.ToString(), result.TextContent);

                // Error is NOT visible
                Assert.Empty(cut.FindAll(RescueCalculationErrorSelector));
            },
            timeout: TimeSpan.FromSeconds(5));  // Increased timeout for WireMock HTTP call
        }

        [Fact]
        public void Calculate_WhenError_DisplaysError()
        {
            // Arrange
            _host.RescueStub().RegisterCalculateRescueTargetError();

            // Act
            var cut = Render<RescuePlannerPage>();

            // Select character (already loaded synchronously)
            cut.Find(CharacterSelector).Change("gordon");

            // Click calculate
            cut.Find(CalculateButtonSelector).Click();

            // Assert – error appears
            cut.WaitForAssertion(() =>
            {
                var button = cut.Find(CalculateButtonSelector);
                Assert.False(button.HasAttribute("disabled"), "Button should not be disabled after error response");

                cut.Find(RescueCalculationErrorSelector);

                Assert.Empty(cut.FindAll(RescueCalculationResultSelector));
            },
            timeout: TimeSpan.FromSeconds(5));
        }
    }
}
