namespace ThunderbirdsBoardGameEngine.GameState.Infrastructure.Persistence.Records
{
    internal sealed class PodVehicleStateRecord
    {
        public Guid GameId { get; set; }

        public string PodVehicleCode { get; set; } = null!;

        public string? LocationCode { get; set; } = null!;

        public GameRecord Game { get; set; } = null!;
    }
}
