using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Features.Migrations
{
    /// <inheritdoc />
    public partial class OptionIdTypeChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InputPath",
                table: "CopyOptions");

            migrationBuilder.AddColumn<Guid>(
                name: "CopyOptionsId",
                table: "Files",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CopyOptionsId",
                table: "CopyOptions",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<int>(
                name: "CopyOptionsId",
                table: "CopyOptions",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "TEXT")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<string>(
                name: "InputPath",
                table: "CopyOptions",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
