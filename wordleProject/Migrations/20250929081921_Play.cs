using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wordleProject.Migrations
{
    /// <inheritdoc />
    public partial class Play : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TimesGuessed",
                table: "Wordlemodel",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TimesGuessed",
                table: "Wordlemodel");
        }
    }
}
