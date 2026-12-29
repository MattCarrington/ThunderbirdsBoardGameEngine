using Microsoft.EntityFrameworkCore;
using ThunderbirdsBoardGameEngine.GameState.Application.Exceptions;
using ThunderbirdsBoardGameEngine.GameState.Domain;
using ThunderbirdsBoardGameEngine.GameState.Domain.Setup.V3;
using ThunderbirdsBoardGameEngine.GameState.Infrastructure.Persistence;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.KnownIdentities;
using Xunit;

namespace ThunderbirdsBoardGameEngine.GameState.EF.IntegrationTests.Persistence
{
    public sealed class GameRepositoryTests
    {
        private const string ConnectionStringEnvironmentVariable = "GAME_STATE_TEST_CONNECTION_STRING";

        private static readonly DateTimeOffset CreatedAtUtc = new(
            2026,
            7,
            28,
            12,
            0,
            0,
            TimeSpan.Zero);

        [Fact]
        public async Task SaveGameSession_ShouldPersistCompleteGame()
        {
            // Arrange
            var options = CreateDbContextOptions();

            var turnOrder = new List<CharacterCode>
            {
                KnownCharacterCodes.Gordon,
                KnownCharacterCodes.LadyPenelope,
            };

            var podVehicles = new List<PodVehicleCode>
            {
                KnownPodVehicleCodes.Mole,
                new("pod-vehicle-2")
            };

            var game = new StandardGameSetupFactory().Create(
                Guid.NewGuid(),
                CreatedAtUtc,
                turnOrder,
                podVehicles);

            try
            {
                await using (var writeContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        writeContext,
                        new GameRecordMapper());

                    // Act
                    await repository.CreateNewGameSession(
                        game,
                        TestContext.Current.CancellationToken);
                }

                // Assert
                await using var readContext = new GameStateDbContext(options);

                var persistedGame = await readContext.Games
                    .AsNoTracking()
                    .Include(record => record.CharacterStates)
                    .Include(record => record.ThunderbirdMachineStates)
                    .Include(record => record.TurnOrderEntries)
                    .SingleAsync(
                        record => record.Id == game.Id,
                        TestContext.Current.CancellationToken);

                Assert.Equal(game.Id, persistedGame.Id);
                Assert.Equal(game.CreatedAtUtc, persistedGame.CreatedAtUtc);
                Assert.Equal(game.SetupVersion, persistedGame.SetupVersion);
                Assert.Equal(game.ActiveTurnIndex, persistedGame.ActiveTurnIndex);

                Assert.Equal(game.Machines.Count, persistedGame.ThunderbirdMachineStates.Count);

                foreach (var expectedMachine in game.Machines)
                {
                    var persistedMachine = Assert.Single(
                        persistedGame.ThunderbirdMachineStates,
                        record =>
                            record.ThunderbirdCode == expectedMachine.Key.Value);

                    Assert.Equal(expectedMachine.Value.Value, persistedMachine.LocationCode);
                }

                Assert.Equal(game.Characters.Count, persistedGame.CharacterStates.Count);

                foreach (var expectedCharacter in game.Characters)
                {
                    var persistedCharacter = Assert.Single(
                        persistedGame.CharacterStates,
                        record =>
                            record.CharacterCode == expectedCharacter.Key.Value);

                    Assert.Equal(expectedCharacter.Value.Value, persistedCharacter.ThunderbirdCode);
                }

                var persistedTurnOrder = persistedGame.TurnOrderEntries
                    .OrderBy(entry => entry.Position)
                    .Select(entry => entry.CharacterCode)
                    .ToArray();

                Assert.Equal(game.TurnOrder.Select(c => c.Value), persistedTurnOrder);
            }
            finally
            {
                await DeleteGame(options, game.Id);
            }
        }

        [Fact]
        public async Task CreateAndGet_ShouldRoundTripCompleteGame()
        {
            // Arrange
            var options = CreateDbContextOptions();

            var turnOrder = new List<CharacterCode>
            {
                KnownCharacterCodes.Alan,
                KnownCharacterCodes.John
            };

            var podVehicles = new List<PodVehicleCode>
            {
                KnownPodVehicleCodes.Mole,
                new("pod-vehicle-2")
            };

            var game = new StandardGameSetupFactory().Create(
                Guid.NewGuid(),
                CreatedAtUtc,
                turnOrder,
                podVehicles);

            try
            {
                await using (var writeContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        writeContext,
                        new GameRecordMapper());

                    await repository.CreateNewGameSession(
                        game,
                        TestContext.Current.CancellationToken);
                }

                await using var readContext = new GameStateDbContext(options);

                var repositoryToRestore = new GameRepository(
                    readContext,
                    new GameRecordMapper());

                // Act
                var restoredGame = await repositoryToRestore.GetGameSessionById(
                    game.Id,
                    TestContext.Current.CancellationToken);

                // Assert
                Assert.NotNull(restoredGame);
                Assert.Equal(game.Id, restoredGame.Id);
                Assert.Equal(game.CreatedAtUtc, restoredGame.CreatedAtUtc);
                Assert.Equal(game.SetupVersion, restoredGame.SetupVersion);
                Assert.Equal(game.Machines.Count, restoredGame.Machines.Count);
                Assert.Equal(game.ActiveTurnIndex, restoredGame.ActiveTurnIndex);

                foreach (var expectedMachine in game.Machines)
                {
                    Assert.True(
                        restoredGame.Machines.TryGetValue(
                            expectedMachine.Key,
                            out var restoredLocation));
                    Assert.Equal(expectedMachine.Value, restoredLocation);

                }

                Assert.Equal(game.Characters.Count, restoredGame.Characters.Count);

                foreach (var expectedCharacter in game.Characters)
                {
                    Assert.True(
                        restoredGame.Characters.TryGetValue(
                            expectedCharacter.Key,
                            out var restoredThunderbird));
                    Assert.Equal(expectedCharacter.Value, restoredThunderbird);
                }

                Assert.Equal(game.TurnOrder, restoredGame.TurnOrder);
            }
            finally
            {
                await DeleteGame(options, game.Id);
            }
        }

        [Fact]
        public async Task GetGameSessionById_ShouldReturnNullForNonExistentGame()
        {
            // Arrange
            var options = CreateDbContextOptions();

            var nonExistentGameId = Guid.NewGuid();

            await using var context = new GameStateDbContext(options);

            var repository = new GameRepository(
                context,
                new GameRecordMapper());

            // Act
            var result = await repository.GetGameSessionById(
                nonExistentGameId,
                TestContext.Current.CancellationToken);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateGameSession_ShouldPersistUpdatedGameAfterChangesMade()
        {
            var options = CreateDbContextOptions();

            var turnOrder = new List<CharacterCode>
            {
                KnownCharacterCodes.Scott,
                KnownCharacterCodes.Virgil
            };

            var podVehicles = new List<PodVehicleCode>
            {
                KnownPodVehicleCodes.Mole,
                new("pod-vehicle-2")
            };

            var game = new StandardGameSetupFactory().Create(
                Guid.NewGuid(),
                CreatedAtUtc,
                turnOrder,
                podVehicles);

            var destination = KnownLocationCodes.Europe;

            try
            {
                await using (var createContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        createContext,
                        new GameRecordMapper());

                    await repository.CreateNewGameSession(
                        game,
                        TestContext.Current.CancellationToken);
                }

                await using (var updateContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        updateContext,
                        new GameRecordMapper());

                    var gameToUpdate =
                        await repository.GetGameSessionById(
                            game.Id,
                            TestContext.Current.CancellationToken);

                    Assert.NotNull(gameToUpdate);

                    gameToUpdate.MoveThunderbirdMachine(
                        KnownThunderbirdCodes.Thunderbird1,
                        destination);

                    gameToUpdate.AdvanceTurn();

                    gameToUpdate.TransferCharacters(
                        [
                            new CharacterAssignment(KnownCharacterCodes.Gordon, KnownThunderbirdCodes.Thunderbird2)
                        ]);

                    await repository.UpdateGameSession(
                        gameToUpdate,
                        TestContext.Current.CancellationToken);
                }

                await using var verificationContext = new GameStateDbContext(options);

                var verificationRepository = new GameRepository(
                    verificationContext,
                    new GameRecordMapper());

                var restoredGame = await verificationRepository.GetGameSessionById(
                    game.Id,
                    TestContext.Current.CancellationToken);

                Assert.NotNull(restoredGame);

                Assert.Equal(destination, restoredGame.Machines[KnownThunderbirdCodes.Thunderbird1]);

                Assert.Equal(KnownThunderbirdCodes.Thunderbird2, restoredGame.Characters[KnownCharacterCodes.Gordon]);

                Assert.Equal(game.CreatedAtUtc, restoredGame.CreatedAtUtc);
                Assert.Equal(game.SetupVersion, restoredGame.SetupVersion);
                Assert.Equal(1, restoredGame.StateVersion);
            }
            finally
            {
                await DeleteGame(options, game.Id);
            }
        }

        [Fact]
        public async Task UpdateSession_ShouldThrowWhenGameDoesNotExist()
        {
            // Arrange
            var options = CreateDbContextOptions();

            var nonExistentGameId = Guid.NewGuid();

            await using var context = new GameStateDbContext(options);

            var repository = new GameRepository(
                context,
                new GameRecordMapper());

            var turnOrder = new List<CharacterCode>
            {
                KnownCharacterCodes.Alan,
                KnownCharacterCodes.John,
                KnownCharacterCodes.Scott,
                KnownCharacterCodes.Virgil
            };

            var podVehicles = new List<PodVehicleCode>
            {
                KnownPodVehicleCodes.Mole,
                new("pod-vehicle-2")
            };

            var nonExistentGame = new StandardGameSetupFactory().Create(
                nonExistentGameId,
                CreatedAtUtc,
                turnOrder,
                podVehicles);

            // Act & Assert
            await Assert.ThrowsAsync<GameNotFoundException>(async () =>
            {
                await repository.UpdateGameSession(
                    nonExistentGame,
                    TestContext.Current.CancellationToken);
            });
        }

        [Fact]
        public async Task UpdateGameSession_ShouldRejectStaleGameState()
        {
            var options = CreateDbContextOptions();

            var turnOrder = new List<CharacterCode>
            {
                KnownCharacterCodes.Gordon,
                KnownCharacterCodes.LadyPenelope,
            };

            var podVehicles = new List<PodVehicleCode>
            {
                KnownPodVehicleCodes.Mole,
                new("pod-vehicle-2")
            };

            var originalGame = new StandardGameSetupFactory().Create(
                Guid.NewGuid(),
                CreatedAtUtc,
                turnOrder,
                podVehicles);

            try
            {
                await using (var createContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        createContext,
                        new GameRecordMapper());

                    await repository.CreateNewGameSession(
                        originalGame,
                        TestContext.Current.CancellationToken);
                }

                Game firstSnapshot;
                Game secondSnapshot;

                await using (var firstReadContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        firstReadContext,
                        new GameRecordMapper());

                    firstSnapshot = await repository.GetGameSessionById(
                            originalGame.Id,
                            TestContext.Current.CancellationToken)
                        ?? throw new InvalidOperationException();
                }

                await using (var secondReadContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        secondReadContext,
                        new GameRecordMapper());

                    secondSnapshot = await repository.GetGameSessionById(
                            originalGame.Id,
                            TestContext.Current.CancellationToken)
                        ?? throw new InvalidOperationException();
                }

                firstSnapshot.MoveThunderbirdMachine(
                    KnownThunderbirdCodes.Thunderbird4,
                    KnownLocationCodes.Europe);

                secondSnapshot.MoveThunderbirdMachine(
                    KnownThunderbirdCodes.Thunderbird4,
                    KnownLocationCodes.SouthPacific);

                await using (var firstWriteContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        firstWriteContext,
                        new GameRecordMapper());

                    await repository.UpdateGameSession(
                        firstSnapshot,
                        TestContext.Current.CancellationToken);
                }

                await using (var secondWriteContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        secondWriteContext,
                        new GameRecordMapper());

                    await Assert.ThrowsAsync<GameStateConcurrencyException>(
                        () => repository.UpdateGameSession(
                            secondSnapshot,
                            TestContext.Current.CancellationToken));
                }

                await using var verificationContext = new GameStateDbContext(options);

                var verificationRepository = new GameRepository(
                    verificationContext,
                    new GameRecordMapper());

                var persistedGame = await verificationRepository.GetGameSessionById(
                    originalGame.Id,
                    TestContext.Current.CancellationToken);

                Assert.NotNull(persistedGame);

                Assert.Equal(
                    KnownLocationCodes.Europe,
                    persistedGame.Machines[KnownThunderbirdCodes.Thunderbird4]);
            }
            finally
            {
                await DeleteGame(options, originalGame.Id);
            }
        }

        [Fact]
        public async Task UpdateGameSession_UpdatesDoNotChangeTurnOrder()
        {
            var options = CreateDbContextOptions();

            var turnOrder = new List<CharacterCode>
            {
                KnownCharacterCodes.Alan,
                KnownCharacterCodes.Scott,
                KnownCharacterCodes.Virgil,
                KnownCharacterCodes.LadyPenelope
            };

            var podVehicles = new List<PodVehicleCode>
            {
                KnownPodVehicleCodes.Mole,
                new("pod-vehicle-2")
            };

            var game = new StandardGameSetupFactory().Create(
               Guid.NewGuid(),
               CreatedAtUtc,
               turnOrder,
               podVehicles);

            try
            {
                await using (var createContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        createContext,
                        new GameRecordMapper());

                    await repository.CreateNewGameSession(
                        game,
                        TestContext.Current.CancellationToken);
                }

                await using (var updateContext = new GameStateDbContext(options))
                {
                    var repository = new GameRepository(
                        updateContext,
                        new GameRecordMapper());

                    var gameToUpdate =
                        await repository.GetGameSessionById(
                            game.Id,
                            TestContext.Current.CancellationToken);

                    Assert.NotNull(gameToUpdate);

                    gameToUpdate.MoveThunderbirdMachine(
                        KnownThunderbirdCodes.Thunderbird3,
                        KnownLocationCodes.GeoStationaryOrbit);

                    gameToUpdate.AdvanceTurn();

                    gameToUpdate.TransferCharacters(
                        [
                            new CharacterAssignment(KnownCharacterCodes.Gordon, KnownThunderbirdCodes.Thunderbird2)
                        ]);

                    await repository.UpdateGameSession(
                        gameToUpdate,
                        TestContext.Current.CancellationToken);
                }

                await using var verificationContext = new GameStateDbContext(options);

                var verificationRepository = new GameRepository(
                    verificationContext,
                    new GameRecordMapper());

                var restoredGame = await verificationRepository.GetGameSessionById(
                    game.Id,
                    TestContext.Current.CancellationToken);

                Assert.NotNull(restoredGame);

                Assert.Equal(turnOrder, restoredGame.TurnOrder);
            }
            finally
            {
                await DeleteGame(options, game.Id);
            }
        }

        private static DbContextOptions<GameStateDbContext>
            CreateDbContextOptions()
        {
            var connectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"{ConnectionStringEnvironmentVariable} must contain the PostgreSQL integration-test connection string.");
            }

            return new DbContextOptionsBuilder<GameStateDbContext>()
                .UseNpgsql(connectionString)
                .Options;
        }

        private static async Task DeleteGame(
            DbContextOptions<GameStateDbContext> options,
            Guid gameId)
        {
            await using var context = new GameStateDbContext(options);

            var persistedGame = await context.Games
                .SingleOrDefaultAsync(
                    record => record.Id == gameId,
                    CancellationToken.None);

            if (persistedGame is null)
            {
                return;
            }

            context.Games.Remove(persistedGame);
            await context.SaveChangesAsync(CancellationToken.None);
        }
    }
}
