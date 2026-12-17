using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ThunderbirdsBoardGameEngine.Api.Exceptions;
using ThunderbirdsBoardGameEngine.Api.Mappers.GameState.V1;
using ThunderbirdsBoardGameEngine.GameState.Application.CreateGame;
using ThunderbirdsBoardGameEngine.GameState.Application.EndTurn;
using ThunderbirdsBoardGameEngine.GameState.Application.GetGame;
using ThunderbirdsBoardGameEngine.GameState.Application.MoveThunderbird;
using ThunderbirdsBoardGameEngine.GameState.Application.TransferCharacters;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.CreateGame;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.EndTurn;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.MoveThunderbirdMachines;
using ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1.TransferCharacters;
using ThunderbirdsBoardGameEngine.GameState.Domain;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;

namespace ThunderbirdsBoardGameEngine.Api.Controllers.GameState.V1
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [AllowAnonymous]
    [EnableRateLimiting("public-api")]
    public class GamesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GamesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateGame([FromBody] CreateGameRequestDto request, CancellationToken cancellationToken)
        {
            var command = new CreateNewGameCommand(
                request.TurnOrder.Select(code => new CharacterCode(code))
                    .ToArray());

            var result = await _mediator.Send(command, cancellationToken);

            return CreatedAtAction(nameof(GetGame), new { gameId = result.GameSession.Id }, result.GameSession.ToDto());
        }

        [HttpGet("{gameId:guid}")]
        public async Task<IActionResult> GetGame([FromRoute] Guid gameId, CancellationToken cancellationToken)
        {
            ValidateGameId(gameId);

            var result = await _mediator.Send(new GetGameQuery(gameId), cancellationToken);

            return Ok(result.GameSession.ToDto());
        }

        [HttpPost("{gameId:guid}/thunderbird-machines/{thunderbirdCode}/movements")]
        public async Task<IActionResult> MoveThunderbirdMachine(
            [FromRoute] Guid gameId,
            [FromRoute] string thunderbirdCode,
            [FromBody] MoveThunderbirdMachineRequestDto request,
            CancellationToken cancellationToken)
        {
            ValidateGameId(gameId);

            var command = new MoveThunderbirdCommand(gameId, new ThunderbirdCode(thunderbirdCode), new LocationCode(request.Destination));

            var result = await _mediator.Send(command, cancellationToken);

            return Ok(result.GameSession.ToDto());
        }

        [HttpPost("{gameId:guid}/character-transfers")]
        public async Task<IActionResult> TransferCharacters([FromRoute] Guid gameId, [FromBody] TransferCharactersRequestDto request, CancellationToken cancellationToken)
        {
            ValidateGameId(gameId);

            if (request.Assignments.Any(assignment => assignment is null))
            {
                throw new BadRequestException("Each character transfer assignment must be non-null.");
            }

            var assignments = request.Assignments
                .Select(assignment => new CharacterAssignment(
                    new CharacterCode(assignment.CharacterCode),
                    new ThunderbirdCode(
                        assignment.DestinationThunderbirdCode)))
                .ToArray();

            var command = new TransferCharactersCommand(gameId, assignments);

            var result = await _mediator.Send(command, cancellationToken);

            return Ok(result.GameSession.ToDto());
        }

        [HttpPost("{gameId:guid}/end-turn")]
        public async Task<IActionResult> EndTurn([FromRoute] Guid gameId, [FromBody] EndTurnRequestDto request, CancellationToken cancellationToken)
        {
            ValidateGameId(gameId);

            var command = new EndTurnCommand(gameId, new CharacterCode(request.ExpectedActiveCharacterCode));

            var result = await _mediator.Send(command, cancellationToken);

            return Ok(result.GameSession.ToDto());
        }

        private static void ValidateGameId(Guid guid)
        {
            if (guid == Guid.Empty)
            {
                throw new BadRequestException("The provided GUID is empty.");
            }
        }
    }
}
