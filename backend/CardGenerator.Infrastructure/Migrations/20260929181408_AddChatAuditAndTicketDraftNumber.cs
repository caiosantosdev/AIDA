using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardGenerator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddChatAuditAndTicketDraftNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ticket_number",
                table: "ticket_drafts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "chats",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ticket_number",
                table: "ticket_drafts");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "chats");
        }
    }
}
