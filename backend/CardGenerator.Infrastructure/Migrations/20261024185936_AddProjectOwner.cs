using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardGenerator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "owner_id",
                table: "projects",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_projects_owner_id",
                table: "projects",
                column: "owner_id");

            migrationBuilder.AddForeignKey(
                name: "fk_projects_users_owner_id",
                table: "projects",
                column: "owner_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_projects_users_owner_id",
                table: "projects");

            migrationBuilder.DropIndex(
                name: "ix_projects_owner_id",
                table: "projects");

            migrationBuilder.DropColumn(
                name: "owner_id",
                table: "projects");
        }
    }
}
