using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Features.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCopyOptionsIdFromBackupFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Files_CopyOptions_CopyOptionsId",
                table: "Files");

            migrationBuilder.DropIndex(
                name: "IX_Files_CopyOptionsId",
                table: "Files");

            migrationBuilder.DropColumn(
                name: "CopyOptionsId",
                table: "Files");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CopyOptionsId",
                table: "Files",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Files_CopyOptionsId",
                table: "Files",
                column: "CopyOptionsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Files_CopyOptions_CopyOptionsId",
                table: "Files",
                column: "CopyOptionsId",
                principalTable: "CopyOptions",
                principalColumn: "CopyOptionsId");
        }
    }
}
