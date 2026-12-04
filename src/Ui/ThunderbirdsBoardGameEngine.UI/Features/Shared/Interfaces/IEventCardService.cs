using ThunderbirdsBoardGameEngine.UI.Features.Shared.ViewModels;

namespace ThunderbirdsBoardGameEngine.UI.Features.Shared.Interfaces
{
    public interface IEventCardService
    {
        IReadOnlyList<ReferenceCardViewModel> GetAll();
    }
}