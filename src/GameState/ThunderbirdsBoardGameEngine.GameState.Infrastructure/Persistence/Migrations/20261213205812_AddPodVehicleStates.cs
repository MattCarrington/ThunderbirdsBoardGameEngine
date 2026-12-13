using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ThunderbirdsBoardGameEngine.GameState.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPodVehicleStates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "game_pod_vehicle_states",
                schema: "game_state",
                columns: table => new
                {
                    GameId = table.Column<Guid>(type: "uuid", nullable: false),
                    PodVehicleCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsConstructed = table.Column<bool>(type: "boolean", nullable: false),
                    LocationCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_pod_vehicle_states", x => new { x.GameId, x.PodVehicleCode });
                    table.ForeignKey(
                        name: "FK_game_pod_vehicle_states_games_GameId",
                        column: x => x.GameId,
                        principalSchema: "game_state",
                        principalTable: "games",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "game_pod_vehicle_states",
                schema: "game_state");
        }
    }
}
