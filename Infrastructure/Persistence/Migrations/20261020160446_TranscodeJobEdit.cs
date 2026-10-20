using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TranscodeJobEdit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastError",
                table: "TranscodeJobs",
                newName: "ErrorMessage");

            migrationBuilder.AddColumn<bool>(
                name: "IsForced",
                table: "TranscodeJobs",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsForced",
                table: "TranscodeJobs");

            migrationBuilder.RenameColumn(
                name: "ErrorMessage",
                table: "TranscodeJobs",
                newName: "LastError");
        }
    }
}
