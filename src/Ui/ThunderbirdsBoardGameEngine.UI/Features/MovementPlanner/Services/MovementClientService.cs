using ThunderbirdsBoardGameEngine.ReferenceData.Core.Identities;
using ThunderbirdsBoardGameEngine.ReferenceData.Runtime.Interfaces;
using ThunderbirdsBoardGameEngine.Rules.Client.Interfaces.V1;
using ThunderbirdsBoardGameEngine.Rules.Contracts.Dtos.V1.Movement.ValidateMovement;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Models;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Services
{
    public class MovementClientService : IMovementClientService
    {
        private readonly IMovementClient _client;
        private readonly ILocationDefinitionCatalog _locationCatalog;

        private readonly Dictionary<string, IReadOnlyList<SelectionOptionViewModel>> _accessibleLocationsCache = [];

        public MovementClientService(IMovementClient client, ILocationDefinitionCatalog locationCatalog)
        {
            _client = client;
            _locationCatalog = locationCatalog;
        }

        public async Task<MovementResultViewModel?> ValidateMovementAsync(
            string thunderbirdCode,
            string startLocationCode,
            string destinationLocationCode,
            IReadOnlyList<string> activeEventCardKeys)
        {
            var request = new ValidateMovementRequestDto
            {
                StartLocation = startLocationCode,
                DestinationLocation = destinationLocationCode,
                ActiveEventCardKeys = activeEventCardKeys
            };

            var result = await _client.ValidateMovementAsync(thunderbirdCode, request);

            if (!result.Success || result.Data is null)
            {
                return null;
            }

            var movementResult = new MovementResultViewModel(
                IsValid: result.Data.IsValid,
                ActionPointCost: result.Data.ActionPointCost,
                SpacesTravelled: result.Data.SpacesTravelled,
                TopSpeed: result.Data.EffectiveTopSpeed ?? 0,
                Route: result.Data.Route
                    .Select(code => _locationCatalog.GetByCode(new LocationCode(code)).DisplayName)
                    .ToList(),
                Messages: result.Data.Messages.ToList());

            return movementResult;
        }

        public async Task<IReadOnlyList<SelectionOptionViewModel>> GetAccessibleLocationsAsync(string thunderbirdCode)
        {
            if (_accessibleLocationsCache.TryGetValue(thunderbirdCode, out var cachedLocations))
            {
                return cachedLocations;
            }

            var result = await _client.GetAccessibleLocationsAsync(thunderbirdCode);

            if (!result.Success || result.Data is null)
            {
                return [];
            }

            var locations = result.Data.AccessibleLocations
                .Select(code => _locationCatalog.GetByCode(new LocationCode(code)))
                .Select(location => new SelectionOptionViewModel(
                    location.Code.Value,
                    location.DisplayName))
                .ToList();

            _accessibleLocationsCache[thunderbirdCode] = locations;
            return locations;
        }
    }
}
