using MediatR;
using ThunderbirdsBoardGameEngine.GameState.Application.Exceptions;
using ThunderbirdsBoardGameEngine.GameState.Domain.Exceptions;
using ThunderbirdsBoardGameEngine.GameState.Domain.Setup.V3;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;

namespace ThunderbirdsBoardGameEngine.GameState.Application.CreateGame
{
    public sealed class CreateNewGameHandler : IRequestHandler<CreateNewGameCommand, CreateNewGameResult>
    {
        private readonly StandardGameSetupFactory _gameFactory;
        private readonly IGameStateIntegrityValidator _gameStateIntegrityValidator;
        private readonly IGameRepository _gameRepository;
        private readonly ICharacterExistenceLookup _characterExistenceLookup;
        private readonly IPodVehicleLookup _podVehicleLookup;

        public CreateNewGameHandler(
            StandardGameSetupFactory standardGameSetupFactory,
            IGameStateIntegrityValidator gameStateIntegrityValidator,
            IGameRepository gameRepository,
            ICharacterExistenceLookup characterExistenceLookup,
            IPodVehicleLookup podVehicleLookup)
        {
            _gameFactory = standardGameSetupFactory;
            _gameStateIntegrityValidator = gameStateIntegrityValidator;
            _gameRepository = gameRepository;
            _characterExistenceLookup = characterExistenceLookup;
            _podVehicleLookup = podVehicleLookup;
        }

        public async Task<CreateNewGameResult> Handle(CreateNewGameCommand request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request.TurnOrder, nameof(request.TurnOrder));

            if (request.TurnOrder.Count < 2)
            {
                throw InvalidTurnOrderException.TooFewCharacters(request.TurnOrder.Count);
            }

            if (request.TurnOrder.Count > 4)
            {
                throw InvalidTurnOrderException.TooManyCharacters(request.TurnOrder.Count);
            }

            if (request.TurnOrder.Count != request.TurnOrder.Distinct().Count())
            {
                throw InvalidTurnOrderException.DuplicateCharacters();
            }

            foreach (var character in request.TurnOrder)
            {
                if (!_characterExistenceLookup.Exists(character))
                {
                    throw CharacterNotFoundException.Create(character);
                }
            }

            var podVehicles = _podVehicleLookup.GetAllPodVehicleCodes();

            var game = _gameFactory.Create(Guid.NewGuid(), DateTimeOffset.UtcNow, request.TurnOrder, podVehicles);

            _gameStateIntegrityValidator.Validate(game);

            await _gameRepository.CreateNewGameSession(game, cancellationToken);

            return new CreateNewGameResult(game);
        }
    }

    public interface IPodVehicleLookup
    {
        IReadOnlyList<PodVehicleCode> GetAllPodVehicleCodes();
    }
}
