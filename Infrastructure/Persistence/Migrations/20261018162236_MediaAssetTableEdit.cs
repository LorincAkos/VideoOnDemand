using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MediaAssetTableEdit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HlsPath",
                table: "MediaAssets");

            migrationBuilder.RenameColumn(
                name: "RawPath",
                table: "MediaAssets",
                newName: "OriginalExtension");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OriginalExtension",
                table: "MediaAssets",
                newName: "RawPath");

            migrationBuilder.AddColumn<string>(
                name: "HlsPath",
                table: "MediaAssets",
                type: "TEXT",
                nullable: true);
        }
    }
}
