using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoLCoach.Summoner.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Matches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MatchId = table.Column<string>(type: "text", nullable: false),
                    Region = table.Column<string>(type: "text", nullable: false),
                    GameCreation = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GameDuration = table.Column<int>(type: "integer", nullable: false),
                    GameMode = table.Column<string>(type: "text", nullable: false),
                    PatchVersion = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "summoners",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    puuid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    region = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    summoner_level = table.Column<int>(type: "integer", nullable: false),
                    profile_icon_id = table.Column<long>(type: "bigint", nullable: false),
                    last_updated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_summoners", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "match_participants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    match_id = table.Column<Guid>(type: "uuid", nullable: false),
                    summoner_id = table.Column<Guid>(type: "uuid", nullable: true),
                    puuid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    champion_id = table.Column<int>(type: "integer", nullable: false),
                    champion_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    kills = table.Column<int>(type: "integer", nullable: false),
                    deaths = table.Column<int>(type: "integer", nullable: false),
                    assists = table.Column<int>(type: "integer", nullable: false),
                    win = table.Column<bool>(type: "boolean", nullable: false),
                    total_minions_killed = table.Column<int>(type: "integer", nullable: false),
                    neutral_minions_killed = table.Column<int>(type: "integer", nullable: false),
                    items_json = table.Column<string>(type: "jsonb", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_match_participants", x => x.id);
                    table.ForeignKey(
                        name: "FK_match_participants_Matches_match_id",
                        column: x => x.match_id,
                        principalTable: "Matches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_match_participants_summoners_summoner_id",
                        column: x => x.summoner_id,
                        principalTable: "summoners",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_match_participants_match_id",
                table: "match_participants",
                column: "match_id");

            migrationBuilder.CreateIndex(
                name: "ix_match_participants_puuid",
                table: "match_participants",
                column: "puuid");

            migrationBuilder.CreateIndex(
                name: "ix_match_participants_summoner_id",
                table: "match_participants",
                column: "summoner_id");

            migrationBuilder.CreateIndex(
                name: "ix_summoners_name_region",
                table: "summoners",
                columns: new[] { "name", "region" });

            migrationBuilder.CreateIndex(
                name: "ix_summoners_puuid",
                table: "summoners",
                column: "puuid",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "match_participants");

            migrationBuilder.DropTable(
                name: "Matches");

            migrationBuilder.DropTable(
                name: "summoners");
        }
    }
}
