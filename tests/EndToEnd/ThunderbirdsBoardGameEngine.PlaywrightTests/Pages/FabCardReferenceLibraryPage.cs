using Microsoft.Playwright;
using ThunderbirdsBoardGameEngine.PlaywrightTests.Support;

namespace ThunderbirdsBoardGameEngine.PlaywrightTests.Pages
{
    public class FabCardReferenceLibraryPage
    {
        private readonly UiContext _ui;
        private readonly TestSettings _settings;
        private IPage Page => _ui.Page;

        public FabCardReferenceLibraryPage(TestSettings settings, UiContext ui)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _ui = ui ?? throw new ArgumentNullException(nameof(ui));
        }

        public async Task GotoAsync()
        {
            await Page.GotoAsync($"{_settings.BaseUrl}/reference/fab-cards");
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Page.WaitForSelectorAsync("h1:text-is('F.A.B. Card Library')");
        }

        public async Task SelectCardAsync(string cardName)
        {
            var cardButton = Page.GetByRole(AriaRole.List, new() { Name = "F.A.B. cards", Exact = true })
                .GetByRole(AriaRole.Button, new() { Name = cardName, Exact = true });

            await cardButton.ClickAsync();
        }

        public async Task GetSelectedCardTitleAsync(string cardName)
        {
            var titleElement = Page.Locator("article h2");
            await Assertions.Expect(titleElement).ToHaveTextAsync(cardName);

            var detailsElement = Page.Locator("article p");
            await Assertions.Expect(detailsElement).ToBeVisibleAsync();
        }
    }
}
