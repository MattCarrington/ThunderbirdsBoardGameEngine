using Bunit;
using GraphQLParser;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Configuration;
using ThunderbirdsBoardGameEngine.GameState.Client.Extensions;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1;
using ThunderbirdsBoardGameEngine.GameState.WireMock;
using ThunderbirdsBoardGameEngine.GameState.WireMock.Stubs.V1;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime;
using ThunderbirdsBoardGameEngine.Rules.Client.Extensions;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.Movement.AccessibleLocations.V1;
using ThunderbirdsBoardGameEngine.Rules.WireMock;
using ThunderbirdsBoardGameEngine.Rules.WireMock.Stubs.V1;
using ThunderbirdsBoardGameEngine.TestUtils.WireMock.xUnit.Fixtures;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.Components;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.IntegrationTests.Pages
{
    [Collection("WireMock")]
    public class GameDashboardPageTests : BunitContext
    {
        private readonly GameStub _gameStub;
        private readonly MovementStub _movementStub;

        public GameDashboardPageTests(WireMockFixture wireMockFixture)
        {
            Register(this);

            var host = wireMockFixture.Host;
            host.Reset();

            _gameStub = host.GameStub();
            _gameStub.RegisterIncorrectHeaderGuard();
            _gameStub.RegisterMissingHeaderGuard();

            _movementStub = host.MovementStub();
            _movementStub.RegisterIncorrectHeaderGuard();
            _movementStub.RegisterMissingHeaderGuard();

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "GameStateClient:BaseAddress", host.Url },
                    { "RulesClient:BaseAddress", host.Url }
                })
                .Build();

            Services.AddReferenceData();
            Services.AddGameStateClients(configuration);
            Services.AddRulesClients(configuration);
            Services.AddUiServices();
        }

        [Fact]
        public void LoadsGameStateOnPageLoad()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var dto = CreateValidGameResponseDto(gameId);

            _gameStub.RegisterGetGameStateSuccess(dto);

            // Act
            var cut = Render<GameDashboardPage>(parameters => parameters
                .Add(p => p.GameId, gameId));

            // Assert
            cut.WaitForAssertion(() =>
            {
                cut.WaitForAssertion(() =>
                {
                    Assert.Contains("Thunderbird 1", cut.Markup);
                    Assert.Contains("South Pacific", cut.Markup);
                    Assert.Contains("Scott", cut.Markup);

                    Assert.Contains("Thunderbird 2", cut.Markup);
                    Assert.Contains("Virgil", cut.Markup);
                    Assert.Contains("John", cut.Markup);
                });
            });
        }

        [Fact]
        public void ShowsErrorMessageOnFailedLoad()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            _gameStub.RegisterGetGameStateNotFound();

            // Act
            var cut = Render<GameDashboardPage>(parameters => parameters
                .Add(p => p.GameId, gameId));

            // Assert
            var notFound = cut.WaitForElement("[data-testid='game-not-found']");

            Assert.Equal("This game could not be found.", notFound.TextContent.Trim());

            Assert.Empty(cut.FindAll("[data-testid='loading-game']"));
        }

        [Fact]
        public async Task RefreshesDashboardOnSuccessfulMoveAsync()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var initialDto = CreateValidGameResponseDto(gameId);

            var moveDto = new GameStateResponseDto
            {
                GameId = gameId,
                ThunderbirdMachines =
                [
                    new()
                    {
                        ThunderbirdCode = KnownThunderbirdCodes.Thunderbird1.Value,
                        LocationCode = "north-atlantic",
                        OccupantCharacterCodes = [
                            KnownCharacterCodes.Scott.Value
                        ]
                    },
                    new()                     {
                        ThunderbirdCode = KnownThunderbirdCodes.Thunderbird2.Value,
                        LocationCode = KnownLocationCodes.Europe.Value,
                        OccupantCharacterCodes = [
                            KnownCharacterCodes.Virgil.Value
                        ]
                    }
                ],
                TurnOrder = [
                    KnownCharacterCodes.Scott.Value,
                    KnownCharacterCodes.Virgil.Value,
                    KnownCharacterCodes.John.Value
                ],
                ActiveCharacterCode = KnownCharacterCodes.Virgil.Value
            };

            var locations = new[] { "europe", "north-atlantic", "south-pacific" };

            _gameStub.RegisterGetGameStateSuccess(initialDto);
            _gameStub.RegisterMoveThunderbirdMachineSuccess(moveDto);

            _movementStub.RegisterGetAccessibleLocationsSuccess(new AccessibleLocationsResponseDto
            {
                AccessibleLocations = locations
            });

            var cut = Render<GameDashboardPage>(parameters => parameters
                .Add(p => p.GameId, gameId));

            // Act     
            var moveButton = cut.WaitForElement("[data-testid='move-thunderbird-1']");

            await moveButton.ClickAsync(new MouseEventArgs());

            cut.WaitForState(() =>
                cut.FindComponents<MoveThunderbirdDialog>().Count == 1);

            var dialog = cut.FindComponent<MoveThunderbirdDialog>();

            dialog.Find("#move-destination").Change("north-atlantic");

            await dialog
                .Find("[data-testid='confirm-move']")
                .ClickAsync(new MouseEventArgs());

            // Assert
            cut.WaitForAssertion(() =>
            {
                Assert.Empty(cut.FindComponents<MoveThunderbirdDialog>());
                Assert.Contains("North Atlantic", cut.Markup);
                Assert.DoesNotContain("South Pacific", cut.Markup);
            });
        }

        [Fact]
        public async Task RefreshesDashboardOnSuccessfulTransfer()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var initialDto = CreateValidGameResponseDto(gameId);

            var transferDto = new GameStateResponseDto
            {
                GameId = gameId,
                ThunderbirdMachines =
                [
                    new()
                    {
                        ThunderbirdCode = KnownThunderbirdCodes.Thunderbird1.Value,
                        LocationCode = KnownLocationCodes.SouthPacific.Value,
                        OccupantCharacterCodes = []
                    },
                    new()
                    {
                        ThunderbirdCode = KnownThunderbirdCodes.Thunderbird2.Value,
                        LocationCode = KnownLocationCodes.SouthPacific.Value,
                        OccupantCharacterCodes = [
                            KnownCharacterCodes.Virgil.Value,
                            KnownCharacterCodes.Scott.Value
                        ]
                    }
                ],
                TurnOrder = [
                    KnownCharacterCodes.Scott.Value,
                    KnownCharacterCodes.Virgil.Value,
                    KnownCharacterCodes.John.Value
                ],
                ActiveCharacterCode = KnownCharacterCodes.Virgil.Value
            };

            _gameStub.RegisterGetGameStateSuccess(initialDto);
            _gameStub.RegisterTransferCharactersSuccess(transferDto);

            var cut = Render<GameDashboardPage>(parameters => parameters
                .Add(p => p.GameId, gameId));

            // Act     
            var transferButton = cut.WaitForElement("[data-testid='transfer-thunderbird-1']");
            transferButton.Click();

            cut.WaitForState(() =>
                cut.FindComponents<TransferCharactersDialog>().Count == 1);

            var dialog = cut.FindComponent<TransferCharactersDialog>();
            dialog.Find("[data-testid='confirm-transfer']").Click();

            // Assert
            cut.WaitForAssertion(() =>
            {
                Assert.Empty(cut.FindComponents<TransferCharactersDialog>());

                var sourceRow = cut.Find("[data-testid='machine-thunderbird-1']");
                var thunderbirdOneFreeOccupancySlots = sourceRow.QuerySelectorAll(".empty-crew-slot");

                var destinationRow = cut.Find("[data-testid='machine-thunderbird-2']");
                var thungbirdTwoFreeOccupancySlots = destinationRow.QuerySelectorAll(".empty-crew-slot");

                Assert.Contains("Free", sourceRow.TextContent);
                Assert.DoesNotContain("Scott", sourceRow.TextContent);
                Assert.Equal(2, thunderbirdOneFreeOccupancySlots.Count);

                Assert.Contains("Virgil", destinationRow.TextContent);
                Assert.Contains("Scott", destinationRow.TextContent);
                Assert.Single(thungbirdTwoFreeOccupancySlots);
            });
        }

        [Fact]
        public async Task RefreshesDashboardOnSuccessfulEndTurn()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var initialDto = CreateValidGameResponseDto(gameId);

            var endTurnDto = new GameStateResponseDto
            {
                GameId = gameId,
                ThunderbirdMachines =
                [
                    new()
                    {
                        ThunderbirdCode = KnownThunderbirdCodes.Thunderbird1.Value,
                        LocationCode = KnownLocationCodes.SouthPacific.Value,
                        OccupantCharacterCodes = [
                            KnownCharacterCodes.Scott.Value
                        ]
                    },
                    new()                     {
                        ThunderbirdCode = KnownThunderbirdCodes.Thunderbird2.Value,
                        LocationCode = KnownLocationCodes.SouthPacific.Value,
                        OccupantCharacterCodes = [
                            KnownCharacterCodes.Virgil.Value
                        ]
                    }
                ],
                TurnOrder = [
                    KnownCharacterCodes.Scott.Value,
                    KnownCharacterCodes.Virgil.Value,
                    KnownCharacterCodes.John.Value
                ],
                ActiveCharacterCode = KnownCharacterCodes.John.Value
            };

            _gameStub.RegisterGetGameStateSuccess(initialDto);
            _gameStub.RegisterEndTurnSuccess(endTurnDto);

            var cut = Render<GameDashboardPage>(parameters => parameters
                .Add(p => p.GameId, gameId));

            // Act     
            var endTurnButton = cut.WaitForElement("[data-testid='end-turn']");
            await endTurnButton.ClickAsync(new MouseEventArgs());

            // Assert
            cut.WaitForAssertion(() =>
            {
                var activeCharacter = cut.Find("[data-testid='active-character']");

                Assert.Contains("John", activeCharacter.TextContent);
                Assert.DoesNotContain("Virgil", activeCharacter.TextContent);
                Assert.DoesNotContain("Scott", activeCharacter.TextContent);
            });
        }

        private static void Register(BunitContext context)
        {
            var module = context.JSInterop.SetupModule("./js/dialog.js");

            module.SetupVoid("show", _ => true)
                .SetVoidResult();

            module.SetupVoid("close", _ => true)
                .SetVoidResult();
        }

        private static GameStateResponseDto CreateValidGameResponseDto(Guid gameId)
        {
            return new GameStateResponseDto
            {
                GameId = gameId,
                ThunderbirdMachines =
                [
                    new()
                    {
                        ThunderbirdCode = KnownThunderbirdCodes.Thunderbird1.Value,
                        LocationCode = KnownLocationCodes.SouthPacific.Value,
                        OccupantCharacterCodes = [
                            KnownCharacterCodes.Scott.Value
                        ]
                    },
                    new()
                    {
                        ThunderbirdCode = KnownThunderbirdCodes.Thunderbird2.Value,
                        LocationCode = KnownLocationCodes.SouthPacific.Value,
                        OccupantCharacterCodes = [
                            KnownCharacterCodes.Virgil.Value
                        ]
                    }
                ],
                TurnOrder = [
                    KnownCharacterCodes.Scott.Value,
                    KnownCharacterCodes.Virgil.Value,
                    KnownCharacterCodes.John.Value
                ],
                ActiveCharacterCode = KnownCharacterCodes.Virgil.Value
            };
        }
    }
}
