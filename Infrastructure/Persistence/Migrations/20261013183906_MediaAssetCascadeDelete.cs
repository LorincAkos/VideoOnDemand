using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MediaAssetCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaAssets_Episodes_EpisodeId",
                table: "MediaAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_MediaAssets_Movies_MovieId",
                table: "MediaAssets");

            migrationBuilder.AddForeignKey(
                name: "FK_MediaAssets_Episodes_EpisodeId",
                table: "MediaAssets",
                column: "EpisodeId",
                principalTable: "Episodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MediaAssets_Movies_MovieId",
                table: "MediaAssets",
                column: "MovieId",
                principalTable: "Movies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MediaAssets_Episodes_EpisodeId",
                table: "MediaAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_MediaAssets_Movies_MovieId",
                table: "MediaAssets");

            migrationBuilder.AddForeignKey(
                name: "FK_MediaAssets_Episodes_EpisodeId",
                table: "MediaAssets",
                column: "EpisodeId",
                principalTable: "Episodes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MediaAssets_Movies_MovieId",
                table: "MediaAssets",
                column: "MovieId",
                principalTable: "Movies",
                principalColumn: "Id");
        }
    }
}
