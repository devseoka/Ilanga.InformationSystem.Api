using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ilanga.InformationSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PopulateRolesRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: ["Id", "ConcurrencyStamp", "CreatedAt", "DeletedAt", "IsDeleted", "LUserUpdate", "Name", "NormalizedName", "SeqNumber", "UpdatedAt"],
                values: new object[,]
                {
                    { "840b86ee-cd87-4e8f-bc16-3d5c11fd28ac", null, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, null, "Configurator", "CONFIGURATOR", 0, null },
                    { "b1beaebb-0b82-405d-b66d-4f5fae70dd66", null, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, null, "Operator", "OPERATOR", 0, null },
                    { "e15987fa-5aff-4d18-8fde-e8f72316461b", null, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, false, null, "Super", "SUPER", 0, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "840b86ee-cd87-4e8f-bc16-3d5c11fd28ac");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "b1beaebb-0b82-405d-b66d-4f5fae70dd66");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: "e15987fa-5aff-4d18-8fde-e8f72316461b");
        }
    }
}
