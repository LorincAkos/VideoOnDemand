using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEntityRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WatchStates",
                table: "WatchStates");

            migrationBuilder.DropIndex(
                name: "IX_WatchStates_UserId_TitleId",
                table: "WatchStates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WatchProgresses",
                table: "WatchProgresses");

            migrationBuilder.DropIndex(
                name: "IX_WatchProgresses_UserId_MediaAssetId",
                table: "WatchProgresses");

            migrationBuilder.DropIndex(
                name: "IX_UploadSessions_MediaAssetId",
                table: "UploadSessions");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "WatchStates");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "WatchProgresses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WatchStates",
                table: "WatchStates",
                columns: new[] { "UserId", "TitleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_WatchProgresses",
                table: "WatchProgresses",
                columns: new[] { "UserId", "MediaAssetId" });

            migrationBuilder.CreateIndex(
                name: "IX_UploadSessions_MediaAssetId",
                table: "UploadSessions",
                column: "MediaAssetId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_WatchStates",
                table: "WatchStates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WatchProgresses",
                table: "WatchProgresses");

            migrationBuilder.DropIndex(
                name: "IX_UploadSessions_MediaAssetId",
                table: "UploadSessions");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "WatchStates",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0)
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "WatchProgresses",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0)
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_WatchStates",
                table: "WatchStates",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WatchProgresses",
                table: "WatchProgresses",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_WatchStates_UserId_TitleId",
                table: "WatchStates",
                columns: new[] { "UserId", "TitleId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WatchProgresses_UserId_MediaAssetId",
                table: "WatchProgresses",
                columns: new[] { "UserId", "MediaAssetId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UploadSessions_MediaAssetId",
                table: "UploadSessions",
                column: "MediaAssetId");
        }
    }
}
