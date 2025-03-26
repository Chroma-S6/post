using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Post.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_Posts_OwnerUserIdId",
                table: "Posts");

            migrationBuilder.DropIndex(
                name: "IX_Posts_OwnerUserIdId",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "OwnerUserIdId",
                table: "Posts");

            migrationBuilder.AddColumn<string>(
                name: "OwnerUserId",
                table: "Posts",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "Posts");

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerUserIdId",
                table: "Posts",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Posts_OwnerUserIdId",
                table: "Posts",
                column: "OwnerUserIdId");

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_Posts_OwnerUserIdId",
                table: "Posts",
                column: "OwnerUserIdId",
                principalTable: "Posts",
                principalColumn: "Id");
        }
    }
}
