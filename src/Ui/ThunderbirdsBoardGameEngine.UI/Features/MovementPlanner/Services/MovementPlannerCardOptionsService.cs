using ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Interfaces;
using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.MovementPlanner.Services
{
    public class MovementPlannerCardOptionsService : IMovementPlannerCardOptionsService
    {
        public IReadOnlyList<CardModifierViewModel> GetSpeedModificationEventCards()
        {
            return
            [
                new CardModifierViewModel("attack-of-the-zombites", "Attack of the Zombites"),
                new CardModifierViewModel("usn-sentinel-missile-strike", "USN Sentinel Missile Strike"),
                new CardModifierViewModel("rocket-malfunction", "Rocket Malfunction")
            ];
        }

        public IReadOnlyList<CardModifierViewModel> GetBlockedMovementEventCards()
        {
            return
            [
                new CardModifierViewModel("icelandic-volcano-eruption", "Icelandic Volcano Eruption")
            ];
        }
    }
}
