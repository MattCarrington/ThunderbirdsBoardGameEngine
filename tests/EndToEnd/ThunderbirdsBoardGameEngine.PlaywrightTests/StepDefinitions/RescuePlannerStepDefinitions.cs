using System;
using Reqnroll;
using ThunderbirdsBoardGameEngine.PlaywrightTests.Pages;

namespace ThunderbirdsBoardGameEngine.PlaywrightTests.StepDefinitions
{
    [Binding]
    public class RescuePlannerStepDefinitions
    {
        private string? _selectedCardName;

        private readonly RescuePlannerPage _page;

        public RescuePlannerStepDefinitions(RescuePlannerPage page)
        {
            _page = page ?? throw new ArgumentNullException(nameof(page));
        }

        [Given("I navigate to the rescue planner page")]
        public async Task GivenINavigateToTheRescuePlannerPage()
        {
            await _page.GotoAsync();
        }

        [Given("the disaster {string} is selected")]
        public async Task GivenTheDisasterIsSelected(string cardName)
        {
            await _page.GotoAsync();

            _selectedCardName = cardName;
            await _page.SelectCardAsync(cardName);
        }

        [Given("the player selects the character {string}")]
        public async Task GivenThePlayerSelectsTheCharacter(string character)
        {
            await _page.SelectCharacterAsync(character);
        }

        [Given("the player marks {string} as being present")]
        public async Task GivenThePlayerMarksAsBeingPresent(string assetName)
        {
            await _page.MarkBonusCheckboxAsync(assetName);
        }

        [Given("the player marks the F.A.B. card {string} as being played")]
        public async Task GivenThePlayerMarksTheF_A_B_CardAsBeingPlayed(string cardName)
        {
            await _page.MarkFabCardCheckboxAsync(cardName);
        }

        [Given("the player marks the event card {string} as being active")]
        public async Task GivenThePlayerMarksTheEventCardAsBeingActive(string cardName)
        {
            await _page.MarkEventCardCheckboxAsync(cardName);
        }

        [When("I select the disaster card {string}")]
        public async Task WhenISelectTheDisasterCard(string cardName)
        {
            _selectedCardName = cardName;
            await _page.SelectCardAsync(cardName);
        }

        [When("the rescue target is calculated")]
        public async Task WhenTheRescueTargetIsCalculated()
        {
            await _page.ClickCalculateButton();
        }

        [Then("the selected card details are displayed")]
        public async Task ThenTheSelectedCardDetailsAreDisplayed()
        {
            await _page.AssertCardDetailsVisibleAsync(_selectedCardName
                ?? throw new InvalidOperationException("No card selected"));
        }

        [Then("the rescue target should be displayed")]
        public async Task ThenTheRescueTargetShouldBeDisplayed()
        {
            await _page.AssertRescueResultDisplayedAsync();
        }

    }
}
