using ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.RescuePlanner.Interfaces
{
    public interface IDisasterCardService
    {
        IReadOnlyList<DisasterCardSummaryViewModel> GetAll();

        DisasterCardViewModel GetByCode(string code);
    }
}