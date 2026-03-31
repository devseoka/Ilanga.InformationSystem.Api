using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ilanga.InformationSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTenantFkFromOperatingSystemsAndVersionsRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Catalogs_OperatingSystems_OperatingSystemId",
                table: "Catalogs");

            migrationBuilder.DropForeignKey(
                name: "FK_OperatingSystems_Manufactures_LTenant",
                table: "OperatingSystems");

            migrationBuilder.DropForeignKey(
                name: "FK_Versions_Manufactures_LTenant",
                table: "Versions");

            migrationBuilder.DropForeignKey(
                name: "FK_Versions_OperatingSystems_OperatingSystemId",
                table: "Versions");

            migrationBuilder.DropIndex(
                name: "IX_Versions_LTenant_Id",
                table: "Versions");

            migrationBuilder.DropIndex(
                name: "IX_Versions_OperatingSystemId",
                table: "Versions");

            migrationBuilder.DropIndex(
                name: "IX_OperatingSystems_LTenant_Id",
                table: "OperatingSystems");

            migrationBuilder.DropIndex(
                name: "IX_Catalogs_OperatingSystemId",
                table: "Catalogs");

            migrationBuilder.DropColumn(
                name: "LTenant",
                table: "Versions");

            migrationBuilder.DropColumn(
                name: "OperatingSystemId",
                table: "Versions");

            migrationBuilder.DropColumn(
                name: "LTenant",
                table: "OperatingSystems");

            migrationBuilder.DropColumn(
                name: "OperatingSystemId",
                table: "Catalogs");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Versions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOperatingSystem",
                table: "Versions",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "OperatingSystems",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "OperatingSystems",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LOperatingSystem",
                table: "Catalogs",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Versions_LOperatingSystem",
                table: "Versions",
                column: "LOperatingSystem");

            migrationBuilder.CreateIndex(
                name: "IX_Versions_Name",
                table: "Versions",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OperatingSystems_Name",
                table: "OperatingSystems",
                column: "Name",
                unique: true,
                filter: "[Name] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_LOperatingSystem",
                table: "Catalogs",
                column: "LOperatingSystem");

            migrationBuilder.AddForeignKey(
                name: "FK_Catalogs_OperatingSystems_LOperatingSystem",
                table: "Catalogs",
                column: "LOperatingSystem",
                principalTable: "OperatingSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Versions_OperatingSystems_LOperatingSystem",
                table: "Versions",
                column: "LOperatingSystem",
                principalTable: "OperatingSystems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Catalogs_OperatingSystems_LOperatingSystem",
                table: "Catalogs");

            migrationBuilder.DropForeignKey(
                name: "FK_Versions_OperatingSystems_LOperatingSystem",
                table: "Versions");

            migrationBuilder.DropIndex(
                name: "IX_Versions_LOperatingSystem",
                table: "Versions");

            migrationBuilder.DropIndex(
                name: "IX_Versions_Name",
                table: "Versions");

            migrationBuilder.DropIndex(
                name: "IX_OperatingSystems_Name",
                table: "OperatingSystems");

            migrationBuilder.DropIndex(
                name: "IX_Catalogs_LOperatingSystem",
                table: "Catalogs");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Versions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "LOperatingSystem",
                table: "Versions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "LTenant",
                table: "Versions",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OperatingSystemId",
                table: "Versions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "OperatingSystems",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "OperatingSystems",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);

            migrationBuilder.AddColumn<string>(
                name: "LTenant",
                table: "OperatingSystems",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "LOperatingSystem",
                table: "Catalogs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "OperatingSystemId",
                table: "Catalogs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Versions_LTenant_Id",
                table: "Versions",
                columns: new[] { "LTenant", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Versions_OperatingSystemId",
                table: "Versions",
                column: "OperatingSystemId");

            migrationBuilder.CreateIndex(
                name: "IX_OperatingSystems_LTenant_Id",
                table: "OperatingSystems",
                columns: new[] { "LTenant", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Catalogs_OperatingSystemId",
                table: "Catalogs",
                column: "OperatingSystemId");

            migrationBuilder.AddForeignKey(
                name: "FK_Catalogs_OperatingSystems_OperatingSystemId",
                table: "Catalogs",
                column: "OperatingSystemId",
                principalTable: "OperatingSystems",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OperatingSystems_Manufactures_LTenant",
                table: "OperatingSystems",
                column: "LTenant",
                principalTable: "Manufactures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Versions_Manufactures_LTenant",
                table: "Versions",
                column: "LTenant",
                principalTable: "Manufactures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Versions_OperatingSystems_OperatingSystemId",
                table: "Versions",
                column: "OperatingSystemId",
                principalTable: "OperatingSystems",
                principalColumn: "Id");
        }
    }
}
