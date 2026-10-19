using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UploadTableEdit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UploadSessions_MediaAssets_MediaAssetEntityId",
                table: "UploadSessions");

            migrationBuilder.DropIndex(
                name: "IX_UploadSessions_MediaAssetEntityId",
                table: "UploadSessions");

            migrationBuilder.DropColumn(
                name: "MediaAssetEntityId",
                table: "UploadSessions");

            migrationBuilder.AddColumn<int>(
                name: "MediaAssetId",
                table: "UploadSessions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "RawPath",
                table: "MediaAssets",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.CreateIndex(
                name: "IX_UploadSessions_MediaAssetId",
                table: "UploadSessions",
                column: "MediaAssetId");

            migrationBuilder.AddForeignKey(
                name: "FK_UploadSessions_MediaAssets_MediaAssetId",
                table: "UploadSessions",
                column: "MediaAssetId",
                principalTable: "MediaAssets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UploadSessions_MediaAssets_MediaAssetId",
                table: "UploadSessions");

            migrationBuilder.DropIndex(
                name: "IX_UploadSessions_MediaAssetId",
                table: "UploadSessions");

            migrationBuilder.DropColumn(
                name: "MediaAssetId",
                table: "UploadSessions");

            migrationBuilder.AddColumn<int>(
                name: "MediaAssetEntityId",
                table: "UploadSessions",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RawPath",
                table: "MediaAssets",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UploadSessions_MediaAssetEntityId",
                table: "UploadSessions",
                column: "MediaAssetEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_UploadSessions_MediaAssets_MediaAssetEntityId",
                table: "UploadSessions",
                column: "MediaAssetEntityId",
                principalTable: "MediaAssets",
                principalColumn: "Id");
        }
    }
}
