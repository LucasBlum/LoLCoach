using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoLCoach.Summoner.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSummonerQueueAndRankSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_summoners_name_region",
                table: "summoners");

            migrationBuilder.AddColumn<string>(
                name: "tag_line",
                table: "summoners",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "QueueId",
                table: "Matches",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "QueueType",
                table: "Matches",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "summoner_rank_snapshots",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    summoner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    queue_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tier = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    rank = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    league_points = table.Column<int>(type: "integer", nullable: false),
                    wins = table.Column<int>(type: "integer", nullable: false),
                    losses = table.Column<int>(type: "integer", nullable: false),
                    recorded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_summoner_rank_snapshots", x => x.id);
                    table.ForeignKey(
                        name: "FK_summoner_rank_snapshots_summoners_summoner_id",
                        column: x => x.summoner_id,
                        principalTable: "summoners",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_summoners_riot_id_region",
                table: "summoners",
                columns: new[] { "name", "tag_line", "region" });

            migrationBuilder.CreateIndex(
                name: "ix_matches_match_id",
                table: "Matches",
                column: "MatchId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_matches_region_queue_type_creation",
                table: "Matches",
                columns: new[] { "Region", "QueueType", "GameCreation" });

            migrationBuilder.CreateIndex(
                name: "ix_rank_snapshots_summoner_queue_recorded_at",
                table: "summoner_rank_snapshots",
                columns: new[] { "summoner_id", "queue_type", "recorded_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "summoner_rank_snapshots");

            migrationBuilder.DropIndex(
                name: "ix_summoners_riot_id_region",
                table: "summoners");

            migrationBuilder.DropIndex(
                name: "ix_matches_match_id",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "ix_matches_region_queue_type_creation",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "tag_line",
                table: "summoners");

            migrationBuilder.DropColumn(
                name: "QueueId",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "QueueType",
                table: "Matches");

            migrationBuilder.CreateIndex(
                name: "ix_summoners_name_region",
                table: "summoners",
                columns: new[] { "name", "region" });
        }
    }
}
