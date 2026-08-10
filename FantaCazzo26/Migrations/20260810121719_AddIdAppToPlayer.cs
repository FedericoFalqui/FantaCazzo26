using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantaCazzo26.Migrations
{
    /// <inheritdoc />
    public partial class AddIdAppToPlayer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdApp",
                table: "players",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdApp",
                table: "players");
        }
    }
}
