using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class WatchHistoryColumnCorrection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WatchProgresses_MediaAssets_MediaAssetEntityId",
                table: "WatchProgresses");

            migrationBuilder.DropForeignKey(
                name: "FK_WatchProgresses_Users_UserEntityId",
                table: "WatchProgresses");

            migrationBuilder.DropForeignKey(
                name: "FK_WatchStates_Titles_TitleEntityId",
                table: "WatchStates");

            migrationBuilder.DropForeignKey(
                name: "FK_WatchStates_Users_UserEntityId",
                table: "WatchStates");

            migrationBuilder.DropIndex(
                name: "IX_WatchStates_TitleEntityId",
                table: "WatchStates");

            migrationBuilder.DropIndex(
                name: "IX_WatchStates_UserEntityId",
                table: "WatchStates");

            migrationBuilder.DropIndex(
                name: "IX_WatchProgresses_MediaAssetEntityId",
                table: "WatchProgresses");

            migrationBuilder.DropIndex(
                name: "IX_WatchProgresses_UserEntityId",
                table: "WatchProgresses");

            migrationBuilder.DropColumn(
                name: "TitleEntityId",
                table: "WatchStates");

            migrationBuilder.DropColumn(
                name: "UserEntityId",
                table: "WatchStates");

            migrationBuilder.DropColumn(
                name: "MediaAssetEntityId",
                table: "WatchProgresses");

            migrationBuilder.DropColumn(
                name: "UserEntityId",
                table: "WatchProgresses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TitleEntityId",
                table: "WatchStates",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserEntityId",
                table: "WatchStates",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MediaAssetEntityId",
                table: "WatchProgresses",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserEntityId",
                table: "WatchProgresses",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WatchStates_TitleEntityId",
                table: "WatchStates",
                column: "TitleEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_WatchStates_UserEntityId",
                table: "WatchStates",
                column: "UserEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_WatchProgresses_MediaAssetEntityId",
                table: "WatchProgresses",
                column: "MediaAssetEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_WatchProgresses_UserEntityId",
                table: "WatchProgresses",
                column: "UserEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_WatchProgresses_MediaAssets_MediaAssetEntityId",
                table: "WatchProgresses",
                column: "MediaAssetEntityId",
                principalTable: "MediaAssets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WatchProgresses_Users_UserEntityId",
                table: "WatchProgresses",
                column: "UserEntityId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WatchStates_Titles_TitleEntityId",
                table: "WatchStates",
                column: "TitleEntityId",
                principalTable: "Titles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WatchStates_Users_UserEntityId",
                table: "WatchStates",
                column: "UserEntityId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
