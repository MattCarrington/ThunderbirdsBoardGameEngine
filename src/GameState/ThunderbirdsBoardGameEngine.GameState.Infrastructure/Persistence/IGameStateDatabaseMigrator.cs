namespace ThunderbirdsBoardGameEngine.GameState.Infrastructure.Persistence
{
    public interface IGameStateDatabaseMigrator
    {
        Task Migrate(CancellationToken cancellationToken = default);
    }
}