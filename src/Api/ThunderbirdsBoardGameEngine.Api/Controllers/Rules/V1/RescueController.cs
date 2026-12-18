using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ThunderbirdsBoardGameEngine.Api.Mappers.Rules.V1;
using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.Rules.Application.Rescue.DetermineFabCardBonus;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.V1.Rescue.CalculateRescueTarget;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.V1.Rescue.DetermineFabCardBonus;

namespace ThunderbirdsBoardGameEngine.Api.Controllers.Rules.V1
{
    [Route("api/rules/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [AllowAnonymous]
    [EnableRateLimiting("public-api")]
    public class RescueController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RescueController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("{disasterCardCode}/target")]
        public async Task<IActionResult> CalculateRescueTarget([FromRoute] string disasterCardCode, [FromBody] CalculateRescueTargetRequestDto request, CancellationToken cancellationToken)
        {
            var query = request.ToQuery(disasterCardCode);

            var response = await _mediator.Send(query, cancellationToken);

            return Ok(response.ToDto());
        }

        [HttpGet("{disasterCardCode}/fab-card-bonus")]
        public async Task<IActionResult> GetApplicableFabCardBonus([FromRoute] string disasterCardCode, CancellationToken cancellationToken)
        {
            var query = new DetermineFabCardBonusQuery(new CardCode(disasterCardCode));

            var result = await _mediator.Send(query, cancellationToken);

            var response = new FabCardBonusResponseDto
            {
                FabCardCode = result.FabCardCode.Value,
                BonusValue = result.BonusValue
            };

            return Ok(response);
        }
    }
}
