using System;
using Reqnroll;
using ThunderbirdsBoardGameEngine.PlaywrightTests.Pages;

namespace ThunderbirdsBoardGameEngine.PlaywrightTests.StepDefinitions
{
    [Binding]
    public class ReferenceLibraryStepDefinitions
    {
        private string? _selectedFabCardName;
        private string? _selectedEventCardName;
        private readonly FabCardReferenceLibraryPage _fabCardReferenceLibraryPage;
        private readonly EventCardReferenceLibraryPage _eventCardReferenceLibraryPage;

        public ReferenceLibraryStepDefinitions(FabCardReferenceLibraryPage fabCardReferenceLibraryPage, EventCardReferenceLibraryPage eventCardReferenceLibraryPage)
        {
            _fabCardReferenceLibraryPage = fabCardReferenceLibraryPage ?? throw new ArgumentNullException(nameof(fabCardReferenceLibraryPage));
            _eventCardReferenceLibraryPage = eventCardReferenceLibraryPage ?? throw new ArgumentNullException(nameof(eventCardReferenceLibraryPage));
        }

        [Given("I navigate to the F.A.B. cards page")]
        public async Task GivenINavigateToTheFabCardsPage()
        {
            await _fabCardReferenceLibraryPage.GotoAsync();
        }

        [Given("I navigate to the Event cards page")]
        public async Task GivenINavigateToTheEventCardsPage()
        {
            await _eventCardReferenceLibraryPage.GotoAsync();
        }

        [When("I select the F.A.B. card {string}")]
        public async Task WhenISelectTheFabCard(string cardTitle)
        {
            _selectedFabCardName = cardTitle;
            await _fabCardReferenceLibraryPage.SelectCardAsync(_selectedFabCardName);
        }

        [When("I select the Event card {string}")]
        public async Task WhenISelectTheEventCard(string cardTitle)
        {
            _selectedEventCardName = cardTitle;
            await _eventCardReferenceLibraryPage.SelectCardAsync(_selectedEventCardName);
        }

        [Then("the selected F.A.B. card details are displayed")]
        public async Task ThenTheSelectedFabCardDetailsAreDisplayed()
        {
            await _fabCardReferenceLibraryPage.GetSelectedCardTitleAsync(_selectedFabCardName
                ?? throw new InvalidOperationException("No F.A.B. card selected"));
        }

        [Then("the selected Event card details are displayed")]
        public async Task ThenTheSelectedEventCardDetailsAreDisplayed()
        {
            await _eventCardReferenceLibraryPage.GetSelectedCardTitleAsync(_selectedEventCardName
                ?? throw new InvalidOperationException("No Event card selected"));
        }

    }
}
