using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardGenerator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMultiRoundGrillMeToChat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "current_round",
                table: "chats",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "last_assigned_grill_me_order",
                table: "chats",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "current_round",
                table: "chats");

            migrationBuilder.DropColumn(
                name: "last_assigned_grill_me_order",
                table: "chats");
        }
    }
}
