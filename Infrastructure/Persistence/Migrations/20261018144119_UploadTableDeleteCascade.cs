using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UploadTableDeleteCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UploadSessions_MediaAssets_MediaAssetId",
                table: "UploadSessions");

            migrationBuilder.AddForeignKey(
                name: "FK_UploadSessions_MediaAssets_MediaAssetId",
                table: "UploadSessions",
                column: "MediaAssetId",
                principalTable: "MediaAssets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UploadSessions_MediaAssets_MediaAssetId",
                table: "UploadSessions");

            migrationBuilder.AddForeignKey(
                name: "FK_UploadSessions_MediaAssets_MediaAssetId",
                table: "UploadSessions",
                column: "MediaAssetId",
                principalTable: "MediaAssets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
