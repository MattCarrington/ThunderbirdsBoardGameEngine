using System.Text;
using System.Text.Json;
using ThunderbirdsBoardGameEngine.Client.Core;
using ThunderbirdsBoardGameEngine.Client.Core.Interfaces;
using ThunderbirdsBoardGameEngine.GameState.Client.Interfaces.V1;
using ThunderbirdsBoardGameEngine.GameState.Client.Routing.V1;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.CreateGame;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.EndTurn;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.MoveThunderbirdMachines;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.TransferCharacters;

namespace ThunderbirdsBoardGameEngine.GameState.Client.Clients.V1
{
    internal class GameClient : IGameClient
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpResponseHandler _httpResponseHandler;

        public GameClient(HttpClient httpClient, IHttpResponseHandler httpResponseHandler)
        {
            _httpClient = httpClient;
            _httpResponseHandler = httpResponseHandler;
        }

        public async Task<ApiResult<GameStateResponseDto>> CreateGameAsync(CreateGameRequestDto request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request, nameof(request));

            var route = ApiRoutes.Games;

            using var message = new HttpRequestMessage(HttpMethod.Post, route)
            {
                Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json")
            };

            using var response = await _httpClient.SendAsync(message, cancellationToken);

            return await _httpResponseHandler.HandleResponseAsync<GameStateResponseDto>(response, cancellationToken);
        }

        public async Task<ApiResult<GameStateResponseDto>> GetGameStateAsync(Guid gameId, CancellationToken cancellationToken = default)
        {
            if (gameId == Guid.Empty)
            {
                throw new ArgumentException("Game ID cannot be empty.", nameof(gameId));
            }

            var route = ApiRoutes.GetGameState(gameId);

            using var message = new HttpRequestMessage(HttpMethod.Get, route);

            using var response = await _httpClient.SendAsync(message, cancellationToken);

            return await _httpResponseHandler.HandleResponseAsync<GameStateResponseDto>(response, cancellationToken);
        }

        public async Task<ApiResult<GameStateResponseDto>> MoveThunderbirdMachineAsync(
            Guid gameId,
            string thunderbirdCode,
            MoveThunderbirdMachineRequestDto request,
            CancellationToken cancellationToken = default)
        {
            if (gameId == Guid.Empty)
            {
                throw new ArgumentException("Game ID cannot be empty.", nameof(gameId));
            }

            if (string.IsNullOrWhiteSpace(thunderbirdCode))
            {
                throw new ArgumentException("Thunderbird code cannot be null or whitespace.", nameof(thunderbirdCode));
            }

            ArgumentNullException.ThrowIfNull(request, nameof(request));

            var route = ApiRoutes.MoveThunderbirdMachine(gameId, thunderbirdCode);

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            using var message = new HttpRequestMessage(HttpMethod.Post, route)
            {
                Content = content
            };

            using var response = await _httpClient.SendAsync(message, cancellationToken);

            return await _httpResponseHandler.HandleResponseAsync<GameStateResponseDto>(response, cancellationToken);
        }

        public async Task<ApiResult<GameStateResponseDto>> TransferCharactersAsync(Guid gameId, TransferCharactersRequestDto request, CancellationToken cancellationToken = default)
        {
            if (gameId == Guid.Empty)
            {
                throw new ArgumentException("Game ID cannot be empty.", nameof(gameId));
            }

            ArgumentNullException.ThrowIfNull(request, nameof(request));

            var route = ApiRoutes.TransferCharacters(gameId);

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            using var message = new HttpRequestMessage(HttpMethod.Post, route)

            {
                Content = content
            };

            using var response = await _httpClient.SendAsync(message, cancellationToken);

            return await _httpResponseHandler.HandleResponseAsync<GameStateResponseDto>(response, cancellationToken);
        }

        public async Task<ApiResult<GameStateResponseDto>> EndTurnAsync(Guid gameId, EndTurnRequestDto request, CancellationToken cancellationToken = default)
        {
            if (gameId == Guid.Empty)
            {
                throw new ArgumentException("Game ID cannot be empty.", nameof(gameId));
            }

            ArgumentNullException.ThrowIfNull(request, nameof(request));

            var route = ApiRoutes.EndTurn(gameId);

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            using var message = new HttpRequestMessage(HttpMethod.Post, route)
            {
                Content = content
            };

            using var response = await _httpClient.SendAsync(message, cancellationToken);

            return await _httpResponseHandler.HandleResponseAsync<GameStateResponseDto>(response, cancellationToken);
        }
    }
}
