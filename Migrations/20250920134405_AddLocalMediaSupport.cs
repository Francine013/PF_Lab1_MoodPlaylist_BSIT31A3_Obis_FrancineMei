using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoodPlaylistGenerator.Migrations
{
    /// <inheritdoc />
    public partial class AddLocalMediaSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Make YouTubeUrl nullable since we now support local files too
            migrationBuilder.AlterColumn<string>(
                name: "YouTubeUrl",
                table: "Songs",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            // Add new columns for local media support
            migrationBuilder.AddColumn<string>(
                name: "LocalFilePath",
                table: "Songs",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OriginalFileName",
                table: "Songs",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MediaType",
                table: "Songs",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0); // YouTube = 0

            migrationBuilder.AddColumn<long>(
                name: "FileSizeBytes",
                table: "Songs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "Songs",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UploadedAt",
                table: "Songs",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LocalFilePath",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "OriginalFileName",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "MediaType",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "FileSizeBytes",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "UploadedAt",
                table: "Songs");

            // Revert YouTubeUrl to non-nullable
            migrationBuilder.AlterColumn<string>(
                name: "YouTubeUrl",
                table: "Songs",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);
        }
    }
}