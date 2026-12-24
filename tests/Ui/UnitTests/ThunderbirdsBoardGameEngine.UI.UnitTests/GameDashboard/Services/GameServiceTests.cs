using System.Net;
using NSubstitute;
using ThunderbirdsBoardGameEngine.Client.Core;
using ThunderbirdsBoardGameEngine.GameState.Client.Interfaces.V1;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.CreateGame;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.EndTurn;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.MoveThunderbirdMachine;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.TransferCharacters;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.ReferenceData.Testing.Builders;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.Mappers;
using ThunderbirdsBoardGameEngine.UI.Features.GameDashboard.Services;
using Xunit;

namespace ThunderbirdsBoardGameEngine.UI.UnitTests.GameDashboard.Services
{
    public class GameServiceTests
    {
        [Fact]
        public async Task CreateGameAsync_WhenCalled_CreatesGameSuccessfully()
        {
            // Arrange
            var dto = CreateValidApiResponseDto(Guid.NewGuid());

            var turnOrder = new List<string> { "scott", "virgil", "john", "gordon" };

            var request = new CreateGameRequestDto
            {
                TurnOrder = turnOrder
            };

            var apiResult = ApiResult<GameStateResponseDto>.SuccessResult(dto, HttpStatusCode.Created);

            var client = Substitute.For<IGameClient>();
            client.CreateGameAsync(Arg.Any<CreateGameRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var game = await service.CreateGameAsync(turnOrder);

            // Assert
            Assert.False(game == Guid.Empty);

            await client.Received(1).CreateGameAsync(
                Arg.Is<CreateGameRequestDto>(request =>
                    request.TurnOrder.SequenceEqual(turnOrder)),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CreateGameAsync_WhenClientReturnsError_ThrowsInvalidOperationException()
        {
            // Arrange
            var turnOrder = new List<string> { "scott", "virgil", "john", "gordon" };

            var request = new CreateGameRequestDto
            {
                TurnOrder = turnOrder
            };

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Error", HttpStatusCode.InternalServerError);

            var client = Substitute.For<IGameClient>();
            client.CreateGameAsync(Arg.Any<CreateGameRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateGameAsync(turnOrder));
        }

        [Fact]
        public async Task CreateGameAsync_WhenClientReturnsNullData_ThrowsInvalidOperationException()
        {
            // Arrange
            var turnOrder = new List<string> { "scott", "virgil", "john", "gordon" };

            var request = new CreateGameRequestDto
            {
                TurnOrder = turnOrder
            };

            var apiResult = ApiResult<GameStateResponseDto>.SuccessResult(null, HttpStatusCode.Created);

            var client = Substitute.For<IGameClient>();
            client.CreateGameAsync(Arg.Any<CreateGameRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateGameAsync(turnOrder));
        }

        [Fact]
        public async Task CreateGameAsync_WhenTurnOrderIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => service.CreateGameAsync(null!));
        }

        [Fact]
        public async Task CreateGameAsync_WhenTurnOrderEmpty_ThrowsArgumentException()
        {
            // Arrange
            var turnOrder = Array.Empty<string>();

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.CreateGameAsync(turnOrder));
        }

        [Fact]
        public async Task CreateGameAsync_WhenTurnOrderHasSinglePlayer_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var turnOrder = new List<string> { "scott" };

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.CreateGameAsync(turnOrder));
        }

        [Fact]
        public async Task CreateGameAsync_WhenTurnOrderHasMoreThanFourPlayers_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var turnOrder = new List<string> { "scott", "virgil", "john", "gordon", "alan" };

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.CreateGameAsync(turnOrder));
        }

        [Fact]
        public async Task CreateGameAsync_WhenTurnOrderHasDuplicatePlayers_ThrowsArgumentException()
        {
            // Arrange
            var turnOrder = new List<string> { "scott", "scott" };

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateGameAsync(turnOrder));
        }

        [Theory]
        [MemberData(nameof(CreateWhiteSpaceData))]
        [InlineData(null)]
        public async Task CreateGameAsync_WhenTurnOrderHasNullOrWhitespacePlayer_ThrowsArgumentException(string? player)
        {
            // Arrange
            var turnOrder = new List<string> { "scott", player };

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateGameAsync(turnOrder));
        }

        [Fact]
        public async Task GetGameAsync_WhenCalled_ReturnsGameSuccessfully()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var dto = CreateValidApiResponseDto(gameId);

            var apiResult = ApiResult<GameStateResponseDto>.SuccessResult(dto, HttpStatusCode.OK);

            var client = Substitute.For<IGameClient>();
            client.GetGameStateAsync(gameId, Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var game = await service.GetGameAsync(gameId);

            // Assert
            Assert.NotNull(game);
            Assert.Equal(gameId, game.GameId);

            await client.Received(1).GetGameStateAsync(gameId, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task GetGameAsync_WhenClientReturnsNotFound_ReturnsNull()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Not Found", HttpStatusCode.NotFound);

            var client = Substitute.For<IGameClient>();
            client.GetGameStateAsync(gameId, Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var game = await service.GetGameAsync(gameId);

            // Assert
            Assert.Null(game);
        }

        [Fact]
        public async Task GetGameAsync_WhenClientReturnsError_ThrowsInvalidOperationException()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Error", HttpStatusCode.InternalServerError);

            var client = Substitute.For<IGameClient>();
            client.GetGameStateAsync(gameId, Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetGameAsync(gameId));
        }

        [Fact]
        public async Task GetGameAsync_WhenClientReturnsNullData_ThrowsInvalidOperationException()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var apiResult = ApiResult<GameStateResponseDto>.SuccessResult(null, HttpStatusCode.OK);

            var client = Substitute.For<IGameClient>();
            client.GetGameStateAsync(gameId, Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.GetGameAsync(gameId));
        }

        [Fact]
        public async Task MoveThunderbirdAsync_WhenCalled_ReturnsSuccessResult()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var thunderbirdCode = "TB1";

            var destinationLocationCode = "LOC1";

            var dto = CreateValidApiResponseDto(gameId);

            var apiResult = ApiResult<GameStateResponseDto>.SuccessResult(dto, HttpStatusCode.OK);

            var client = Substitute.For<IGameClient>();
            client.MoveThunderbirdMachineAsync(gameId, thunderbirdCode, Arg.Any<MoveThunderbirdMachineRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var result = await service.MoveThunderbirdAsync(gameId, thunderbirdCode, destinationLocationCode);

            // Assert
            Assert.Equal(ThunderbirdMovementOutcome.Success, result.Outcome);
            await client.Received(1).MoveThunderbirdMachineAsync(gameId, thunderbirdCode, Arg.Any<MoveThunderbirdMachineRequestDto>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task MoveThunderbirdAsync_WhenClientReturnsUnprocessableEntity_ReturnsRejectedResult()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var thunderbirdCode = "TB1";

            var destinationLocationCode = "LOC1";

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Unprocessable Entity", HttpStatusCode.UnprocessableEntity);

            var client = Substitute.For<IGameClient>();
            client.MoveThunderbirdMachineAsync(gameId, thunderbirdCode, Arg.Any<MoveThunderbirdMachineRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var result = await service.MoveThunderbirdAsync(gameId, thunderbirdCode, destinationLocationCode);

            // Assert
            Assert.Equal(ThunderbirdMovementOutcome.Rejected, result.Outcome);
        }

        [Fact]
        public async Task MoveThunderbirdAsync_WhenClientReturnsNotFound_ReturnsNotFoundResult()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var thunderbirdCode = "TB1";

            var destinationLocationCode = "LOC1";

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Not Found", HttpStatusCode.NotFound);

            var client = Substitute.For<IGameClient>();
            client.MoveThunderbirdMachineAsync(gameId, thunderbirdCode, Arg.Any<MoveThunderbirdMachineRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var result = await service.MoveThunderbirdAsync(gameId, thunderbirdCode, destinationLocationCode);

            // Assert
            Assert.Equal(ThunderbirdMovementOutcome.NotFound, result.Outcome);
        }

        [Fact]
        public async Task MoveThunderbirdAsync_WhenClientReturnsError_ThrowsInvalidOperationException()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var thunderbirdCode = "TB1";

            var destinationLocationCode = "LOC1";

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Error", HttpStatusCode.InternalServerError);

            var client = Substitute.For<IGameClient>();
            client.MoveThunderbirdMachineAsync(gameId, thunderbirdCode, Arg.Any<MoveThunderbirdMachineRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.MoveThunderbirdAsync(gameId, thunderbirdCode, destinationLocationCode));
        }

        [Theory]
        [MemberData(nameof(CreateWhiteSpaceData))]
        [InlineData(null)]
        public async Task MoveThunderbirdAsync_WhenDestinationLocationCodeIsNullOrWhitespace_ThrowsArgumentException(string? destinationLocationCode)
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var thunderbirdCode = "TB1";

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAnyAsync<ArgumentException>(() => service.MoveThunderbirdAsync(gameId, thunderbirdCode, destinationLocationCode));
        }

        [Fact]
        public async Task TransferCharactersAsync_WhenValidSingleTransfer_BuildsSingleAssignmentRequest()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: "TB1",
                DestinationThunderbirdCode: "TB2",
                ReturningCharacterCode: null
            );

            var dto = CreateValidApiResponseDto(gameId);

            var apiResult = ApiResult<GameStateResponseDto>.SuccessResult(dto, HttpStatusCode.OK);

            TransferCharactersRequestDto? capturedRequest = null;

            var client = Substitute.For<IGameClient>();
            client
                .TransferCharactersAsync(
                    gameId,
                    Arg.Do<TransferCharactersRequestDto>(
                        request => capturedRequest = request),
                    Arg.Any<CancellationToken>())
                .Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            await service.TransferCharactersAsync(gameId, selection);

            // Assert
            Assert.NotNull(capturedRequest);

            var assignment = Assert.Single(capturedRequest.Assignments);
            Assert.Equal(selection.CharacterCode, assignment.CharacterCode);
            Assert.Equal(selection.DestinationThunderbirdCode, assignment.DestinationThunderbirdCode);
        }

        [Fact]
        public async Task TransferCharactersAsync_WhenValidReciprocalSwap_BuildsTwoAssignments()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: "TB1",
                DestinationThunderbirdCode: "TB2",
                ReturningCharacterCode: "CHAR2"
            );

            var dto = CreateValidApiResponseDto(gameId);

            var apiResult = ApiResult<GameStateResponseDto>.SuccessResult(dto, HttpStatusCode.OK);

            TransferCharactersRequestDto? capturedRequest = null;

            var client = Substitute.For<IGameClient>();
            client
                .TransferCharactersAsync(
                    gameId,
                    Arg.Do<TransferCharactersRequestDto>(
                        request => capturedRequest = request),
                    Arg.Any<CancellationToken>())
                .Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            await service.TransferCharactersAsync(gameId, selection);

            // Assert
            Assert.NotNull(capturedRequest);
            Assert.Equal(2, capturedRequest.Assignments.Count);

            var assignment1 = Assert.Single(capturedRequest.Assignments, a => a.CharacterCode == selection.CharacterCode);
            Assert.Equal(selection.DestinationThunderbirdCode, assignment1.DestinationThunderbirdCode);
            Assert.Equal(selection.CharacterCode, assignment1.CharacterCode);

            var assignment2 = Assert.Single(capturedRequest.Assignments, a => a.CharacterCode == selection.ReturningCharacterCode);
            Assert.Equal(selection.SourceThunderbirdCode, assignment2.DestinationThunderbirdCode);
            Assert.Equal(selection.ReturningCharacterCode, assignment2.CharacterCode);
        }

        [Fact]
        public async Task TransferCharactersAsync_SuccessfulResponse_ReturnsMappedGameState()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: "TB1",
                DestinationThunderbirdCode: "TB2",
                ReturningCharacterCode: "CHAR2"
            );

            var dto = CreateValidApiResponseDto(gameId);

            var apiResult = ApiResult<GameStateResponseDto>.SuccessResult(dto, HttpStatusCode.OK);

            var client = Substitute.For<IGameClient>();
            client.TransferCharactersAsync(gameId, Arg.Any<TransferCharactersRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var result = await service.TransferCharactersAsync(gameId, selection);

            // Assert
            Assert.Equal(CharacterTransferOutcome.Success, result.Outcome);
            Assert.NotNull(result.UpdatedGameState);
            Assert.Equal(gameId, result.UpdatedGameState.GameId);

            await client.Received(1).TransferCharactersAsync(gameId, Arg.Any<TransferCharactersRequestDto>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task TransferCharactersAsync_WhenClientReturnsUnprocessableEntity_ReturnsRejectedResult()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: "TB1",
                DestinationThunderbirdCode: "TB2",
                ReturningCharacterCode: null
            );

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Unprocessable Entity", HttpStatusCode.UnprocessableEntity);

            var client = Substitute.For<IGameClient>();
            client.TransferCharactersAsync(gameId, Arg.Any<TransferCharactersRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var result = await service.TransferCharactersAsync(gameId, selection);

            // Assert
            Assert.Equal(CharacterTransferOutcome.Rejected, result.Outcome);
            Assert.Null(result.UpdatedGameState);
        }

        [Fact]
        public async Task TransferCharactersAsync_WhenClientReturnsNotFound_ReturnsNotFoundResult()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: "TB1",
                DestinationThunderbirdCode: "TB2",
                ReturningCharacterCode: null
            );

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Not Found", HttpStatusCode.NotFound);

            var client = Substitute.For<IGameClient>();
            client.TransferCharactersAsync(gameId, Arg.Any<TransferCharactersRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var result = await service.TransferCharactersAsync(gameId, selection);

            // Assert
            Assert.Equal(CharacterTransferOutcome.NotFound, result.Outcome);
            Assert.Null(result.UpdatedGameState);
        }

        [Fact]
        public async Task TransferCharactersAsync_WhenClientReturnsError_ThrowsInvalidOperationException()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: "TB1",
                DestinationThunderbirdCode: "TB2",
                ReturningCharacterCode: null
            );

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Error", HttpStatusCode.InternalServerError);

            var client = Substitute.For<IGameClient>();
            client.TransferCharactersAsync(gameId, Arg.Any<TransferCharactersRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.TransferCharactersAsync(gameId, selection));
        }

        [Fact]
        public async Task TransferCharactersAsync_WhenSelectionIsNull_ThrowsArgumentNullException()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => service.TransferCharactersAsync(gameId, null!));
        }

        [Theory]
        [MemberData(nameof(CreateWhiteSpaceData))]
        [InlineData(null)]
        public async Task TransferCharactersAsync_WhenCharacterCodeIsNullOrWhitespace_ThrowsArgumentException(string? characterCode)
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: characterCode,
                SourceThunderbirdCode: "TB1",
                DestinationThunderbirdCode: "TB2",
                ReturningCharacterCode: null
            );

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAnyAsync<ArgumentException>(() => service.TransferCharactersAsync(gameId, selection));
        }

        [Theory]
        [MemberData(nameof(CreateWhiteSpaceData))]
        [InlineData(null)]
        public async Task TransferCharactersAsync_WhenDestinationThunderbirdCodeIsNullOrWhitespace_ThrowsArgumentException(string? destinationThunderbirdCode)
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: "TB1",
                DestinationThunderbirdCode: destinationThunderbirdCode,
                ReturningCharacterCode: null
            );

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAnyAsync<ArgumentException>(() => service.TransferCharactersAsync(gameId, selection));
        }

        [Fact]
        public async Task TransferCharactersAsync_WhenSourceAndDestinationThunderbirdCodesAreSame_ThrowsArgumentException()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: "thunderbirdCode",
                DestinationThunderbirdCode: "thunderbirdCode",
                ReturningCharacterCode: null
            );

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAnyAsync<ArgumentException>(() => service.TransferCharactersAsync(gameId, selection));
        }

        [Fact]
        public async Task TransferCharactersAsync_WhenReturningCharacterCodeIsSameAsCharacterCode_ThrowsArgumentException()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: "TB1",
                DestinationThunderbirdCode: "TB2",
                ReturningCharacterCode: "CHAR1"
            );

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAnyAsync<ArgumentException>(() => service.TransferCharactersAsync(gameId, selection));
        }

        [Theory]
        [MemberData(nameof(CreateWhiteSpaceData))]
        public async Task TransferCharactersAsync_WhenReturningCharacterCodeIsWhitespace_ThrowsArgumentException(string returningCharacterCode)
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: "TB1",
                DestinationThunderbirdCode: "TB2",
                ReturningCharacterCode: returningCharacterCode
            );

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAnyAsync<ArgumentException>(() => service.TransferCharactersAsync(gameId, selection));
        }

        [Theory]
        [MemberData(nameof(CreateWhiteSpaceData))]
        [InlineData(null)]
        public async Task TransferCharactersAsync_WhenSourceThunderbirdCodeIsNullOrWhitespace_ThrowsArgumentException(string? sourceThunderbirdCode)
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var selection = new CharacterTransferSelection
            (
                CharacterCode: "CHAR1",
                SourceThunderbirdCode: sourceThunderbirdCode,
                DestinationThunderbirdCode: "TB2",
                ReturningCharacterCode: "CHAR2"
            );

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAnyAsync<ArgumentException>(() => service.TransferCharactersAsync(gameId, selection));
        }

        [Fact]
        public async Task EndTurnAsync_WhenCalled_ReturnsSuccessResult()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var activeCharacterCode = "scott";
            var dto = CreateValidApiResponseDto(gameId);

            var apiResult = ApiResult<GameStateResponseDto>.SuccessResult(dto, HttpStatusCode.OK);

            var client = Substitute.For<IGameClient>();
            client.EndTurnAsync(gameId, Arg.Any<EndTurnRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var result = await service.EndTurnAsync(gameId, activeCharacterCode);

            // Assert
            Assert.Equal(EndTurnOutcome.Success, result.Outcome);
            Assert.NotNull(result.UpdatedGameState);
            Assert.Equal(gameId, result.UpdatedGameState.GameId);

            await client.Received(1).EndTurnAsync(gameId, Arg.Any<EndTurnRequestDto>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task EndTurnAsync_WhenClientReturnsConflict_ReturnsConflictResult()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var activeCharacterCode = "scott";

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Conflict", HttpStatusCode.Conflict);

            var client = Substitute.For<IGameClient>();
            client.EndTurnAsync(gameId, Arg.Any<EndTurnRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var result = await service.EndTurnAsync(gameId, activeCharacterCode);

            // Assert
            Assert.Equal(EndTurnOutcome.Conflict, result.Outcome);
            Assert.Null(result.UpdatedGameState);
        }

        [Fact]
        public async Task EndTurnAsync_WhenClientReturnsNotFound_ReturnsNotFoundResult()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var activeCharacterCode = "scott";

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Not Found", HttpStatusCode.NotFound);

            var client = Substitute.For<IGameClient>();
            client.EndTurnAsync(gameId, Arg.Any<EndTurnRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act
            var result = await service.EndTurnAsync(gameId, activeCharacterCode);

            // Assert
            Assert.Equal(EndTurnOutcome.NotFound, result.Outcome);
            Assert.Null(result.UpdatedGameState);
        }

        [Fact]
        public async Task EndTurnAsync_WhenClientReturnsError_ThrowsInvalidOperationException()
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var activeCharacterCode = "scott";

            var apiResult = ApiResult<GameStateResponseDto>.Failure("Error", HttpStatusCode.InternalServerError);

            var client = Substitute.For<IGameClient>();

            client.EndTurnAsync(gameId, Arg.Any<EndTurnRequestDto>(), Arg.Any<CancellationToken>()).Returns(apiResult);

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.EndTurnAsync(gameId, activeCharacterCode));
        }

        [Theory]
        [MemberData(nameof(CreateWhiteSpaceData))]
        [InlineData(null)]
        public async Task EndTurnAsync_WhenActiveCharacterCodeIsNullOrWhitespace_ThrowsArgumentException(string? activeCharacterCode)
        {
            // Arrange
            var gameId = Guid.NewGuid();

            var client = Substitute.For<IGameClient>();

            var service = CreateGameService(client);

            // Act & Assert
            await Assert.ThrowsAnyAsync<ArgumentException>(() => service.EndTurnAsync(gameId, activeCharacterCode));
        }

        private static GameStateResponseDto CreateValidApiResponseDto(Guid gameId)
        {
            return new GameStateResponseDto
            {
                GameId = gameId,
                ThunderbirdMachines = [],
                TurnOrder =
                [
                    "scott", "virgil", "john", "gordon"
                ],
                ActiveCharacterCode = "scott"
            };
        }

        private static GameService CreateGameService(IGameClient client)
        {
            var thunderbirdCatalog = Substitute.For<IThunderbirdDefinitionCatalog>();
            var locationCatalog = Substitute.For<ILocationDefinitionCatalog>();
            var characterCatalog = Substitute.For<ICharacterDefinitionCatalog>();
            characterCatalog.GetByCode(Arg.Any<CharacterCode>())
                .Returns(ci => ReferenceDefinitionFactory.Character(ci.Arg<CharacterCode>(), $"Character {ci.Arg<CharacterCode>().Value}"));

            var mapper = new GameDashboardMapper(thunderbirdCatalog, locationCatalog, characterCatalog);

            return new GameService(client, mapper);
        }

        public static TheoryData<string> CreateWhiteSpaceData()
        {
            var data = new TheoryData<string>
            {
                string.Empty,
                " ",
                "\t",
                "\n",
                new string(' ', 100),
                "\r",
                "\r\n"
            };

            return data;
        }
    }
}
