namespace ThunderbirdsBoardGameEngine.GameState.Contracts.Dtos.V1
{
    /// <summary>
    /// Represents the state of a pod vehicle.
    /// </summary>
    public record PodVehicleStateDto
    {
        /// <summary>
        /// Gets or initializes the pod vehicle code.
        /// </summary>
        public string PodVehicleCode { get; init; } = string.Empty;

        /// <summary>
        /// Gets a value indicating whether the game state has been constructed.
        /// </summary>
        public bool IsConstructed { get; init; }
    }
}
