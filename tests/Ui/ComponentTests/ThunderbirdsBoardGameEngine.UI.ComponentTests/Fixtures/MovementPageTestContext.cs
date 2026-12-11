using Bunit;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Interfaces;

namespace ThunderbirdsBoardGameEngine.UI.ComponentTests.Fixtures
{
    public sealed class MovementPageTestContext
    {
        public IThunderbirdMovementOptionsService ThunderbirdService { get; }
            = Substitute.For<IThunderbirdMovementOptionsService>();

        public IMovementClientService MovementService { get; }
            = Substitute.For<IMovementClientService>();

        public IMovementPlannerCardOptionsService EventCardMovementService { get; }
            = Substitute.For<IMovementPlannerCardOptionsService>();

        public MovementPageTestContext(BunitContext context)
        {
            context.Services.AddSingleton(ThunderbirdService);
            context.Services.AddSingleton(MovementService);
            context.Services.AddSingleton(EventCardMovementService);
        }
    }
}