using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PsychologicalForumManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class upMoodRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPrivate",
                table: "MoodRecords");

            migrationBuilder.DropColumn(
                name: "MoodIcon",
                table: "MoodRecords");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "MoodRecords");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPrivate",
                table: "MoodRecords",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MoodIcon",
                table: "MoodRecords",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "MoodRecords",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }
    }
}
