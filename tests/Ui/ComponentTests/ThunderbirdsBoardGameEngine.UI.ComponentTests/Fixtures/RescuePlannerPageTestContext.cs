using Bunit;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.Interfaces;

namespace ThunderbirdsBoardGameEngine.UI.ComponentTests.Fixtures
{
    public sealed class RescuePlannerPageTestContext
    {
        public IRescueClientService RescueClientService { get; }
            = Substitute.For<IRescueClientService>();

        public IDisasterCardService DisasterCardService { get; }
            = Substitute.For<IDisasterCardService>();

        public ICharacterService CharacterService { get; }
            = Substitute.For<ICharacterService>();

        public IRescuePlannerCardOptionsService RescueCalculationModifierService { get; }
            = Substitute.For<IRescuePlannerCardOptionsService>();

        public RescuePlannerPageTestContext(BunitContext context)
        {
            context.Services.AddSingleton(RescueClientService);
            context.Services.AddSingleton(DisasterCardService);
            context.Services.AddSingleton(CharacterService);
            context.Services.AddSingleton(RescueCalculationModifierService);
        }
    }
}