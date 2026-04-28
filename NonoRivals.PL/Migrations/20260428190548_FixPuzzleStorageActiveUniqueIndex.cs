using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class FixPuzzleStorageActiveUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tblPuzzleStorages_PlayerId_DifficultyId",
                table: "tblPuzzleStorages");

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1b476a39-ea8d-41bc-ad0a-467883fd8f9b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1bc4bac9-0caa-4a84-b729-d4db99be02d3"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("210401b2-db3c-43d1-b1de-9a14e3353911"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("29b4ae23-6ccf-4d2b-82cc-dd2b1dc8a723"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4087c18b-3f47-45ee-ac07-3d3a8a46494a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("49a68570-bc7c-4e92-a10a-7d47eb6d3fb3"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4a6d67bf-8b7b-4a37-8df9-bade9b901d6e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("56e23754-839c-45f3-bb36-f1ea950010f1"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("59f75471-ed48-448a-82b1-57a17758b3fe"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5e885591-65c9-41d0-bc5c-76ef5d1c0f8d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("693021cc-ef38-4048-8a13-fc92da8f1d9d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6ed4c12d-fac9-4460-a1ec-2e674b752202"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("717138e1-f0a1-486c-ba99-7675044c6be0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("86de3a47-362d-4099-a2fc-114992d39e12"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8ebea95b-d54f-4c07-9b96-92f116fd31b6"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("94f8dfcd-df3f-4f76-bd19-558984ccacf1"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("98328a39-0905-4918-8f9f-43e55c34b572"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a38285de-fff1-48ec-b1ca-26d17eb95c7b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c6cb359e-a413-438e-8d13-6b4fb9d2daa3"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("eec8d303-3b27-483e-9f7b-4d1054511d25"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("585226fc-38d5-4d31-af03-1101a24fa151"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("06201a2d-0f65-4cb4-ae7b-b4312f16a20e"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("09e8a2f2-fba3-49d2-a34a-193e8d538418"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("1ba95f1b-d890-4ec7-b69f-abcfb04d1854"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("3f6b6bcf-e89c-41b8-9b89-75b3d04f90e9"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("4f9aac42-21d8-4aa3-9747-70380fc14196"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("54ba89ed-e072-44db-9612-24d1f652e778"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("649f6387-fbd5-4b5c-97af-f68199d3f44f"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6b8d7c16-8c1e-4147-beda-bcdc52672161"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6cad696e-11d5-4ca1-a768-08cc98bf475b"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6cdb8161-e1b8-4be7-b90d-af4455ed20f6"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8077b3c7-c14e-4c88-9474-d3f24f30b2d7"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("9bbdf6b4-b51b-4ea5-8901-168b23244909"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("a812d544-5fb3-46c3-88fe-54ae206609a7"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("b43fb154-c0a4-4093-8022-23d223281a22"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d96f0e18-ce4d-4469-91d2-e642393e210d"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e6a579b1-71d8-4159-87da-ad265203794d"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("ebb7df9f-fa69-4f74-8a19-88f8964a5414"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("f04e49f5-3242-49a1-9031-acbb1ca1c5eb"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("f40a9078-0d9e-40b8-98fd-70e69cb682c9"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("f8084592-e012-4c8f-b3ec-7ccc22560d06"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("1bd796be-5ba9-47ca-9a86-86d0e537d4d3"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("fedbb077-dd5f-46c6-a5e1-071186073f82"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("0055384e-c589-4c87-bc9e-168b693c9612"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("3594dc63-59f0-449d-bb73-8e45a2d68936"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("87123ddd-7b7b-424e-8ea3-28fdeafd3ad3"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("92b0cc83-088f-495a-9149-9b35e5de61a8"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("3a587b4e-8acb-40f7-a92f-c858ee23cb20"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("0d00d81a-c641-47f8-a4ca-6b81324394cc"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("2c6970ad-4bee-4a40-b58b-44aab3b4e2b0"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("3c31eb02-0c2d-45c0-9604-8cca8b4b8f84"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("73afdbfc-bc1f-4952-b06e-024875af41b8"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("0a578254-f234-4c4d-bd75-99fd4f81cdf6"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("c118102c-1590-4da6-8747-53db4d994e46"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("90818d81-c080-46f7-9765-4df42714b873"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("a59ec3cd-a26f-4166-9686-d46443927940"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("e2ebd152-3f74-4ea8-ac84-8615fec05dbb"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("03b038b2-de86-4d03-8a77-20c77b44025f"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("d57cd8b8-ecb0-47de-b573-bc4ad7ee27cf"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("2fa507f0-1fb4-42e3-9bad-82cc8c221f0a"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("9d929a36-bbbb-4cc0-aa68-2528165ffbef"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0846e555-7632-4afa-a38b-e3569ade975e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("17b50d2b-3d3e-4389-b8ed-74c5692d0bb3"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2d1ab889-ecaa-4a48-bb77-1a7874c54618"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("713d18ee-d477-45ed-8a0e-b5e8eb28ebae"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b6218619-c0da-4e18-86d6-e79ba33e56c4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b929894c-c33a-4942-8142-b90af08a7f61"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d1bc8f27-9708-4ff3-96d7-1e83dfaba47c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e7eea1b3-aad2-4b95-b09c-6e624b2aec21"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ee2a1fe6-126f-40a4-9e4c-f4da83d7bb30"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8e88a2f7-88f4-45b1-a762-2581af1e7c28"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("cde68e64-376a-4b56-94be-de6bc768a946"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("d3319d6a-0427-4621-bfc5-5aeb9f1a6f55"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("ee17aeaf-0abd-4eef-9384-92fee75b4792"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("6884688a-45bc-4b59-a054-6902e818186c"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("06f00044-4b1b-4a43-a656-6a09da4e63ab"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2594fbdf-c3a3-435f-8efe-431ca8f3594e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("50bddd63-3ffc-4d1e-9dcf-ac05b82f56a3"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c353be9f-aac5-495b-aa91-52fbbe25cc1e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("eed1ec5b-4290-41ca-8c4b-4dd1a79e3e32"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("a3706f8f-c291-4266-b9f6-87003d561d91"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9717944f-487f-4c1a-b482-15cbe8562791"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a62a66b7-e8df-4513-9b89-a9f5865eda89"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("bbd02957-d906-4e6a-8832-a295df7fefe9"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c4587b71-ca6f-44fc-802e-a895a933240f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bdbe571e-1343-45c5-903a-52a964f9c7cc"));

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("02f26b53-4f79-4419-9cbe-a39822d17c17"), 92, 89, "89-92" },
                    { new Guid("076cad3f-465e-4e1a-812a-62e3017acf12"), 24, 21, "21-24" },
                    { new Guid("12fe454a-896d-4e5c-bc18-2001486cd773"), 76, 73, "73-76" },
                    { new Guid("20267942-f10a-4cbb-957d-49ace6006df8"), 56, 53, "53-56" },
                    { new Guid("27ded111-4152-4457-96e2-904c67415146"), 44, 41, "41-44" },
                    { new Guid("39425327-d4ee-452b-aa02-da1f1d59c932"), 36, 33, "33-36" },
                    { new Guid("3ea0c0d8-e856-4462-8039-91891290c19b"), 12, 9, "9-12" },
                    { new Guid("4231cdee-61d3-4e44-a57e-d3e58a86096e"), 80, 77, "77-80" },
                    { new Guid("490d8863-0a3c-48cc-a392-f35782ae4872"), 72, 69, "69-72" },
                    { new Guid("49fe9471-2d10-4c8f-8c7f-ba8829047ef7"), 16, 13, "13-16" },
                    { new Guid("65a30031-26f6-471f-97ba-20bd72a1a16b"), 84, 81, "81-84" },
                    { new Guid("6c804b70-71d7-4ea2-88ee-838896b8dee0"), 100, 97, "97-100" },
                    { new Guid("6ef7033a-72f5-4f92-bed3-173c9abc31d8"), 4, 0, "0-4" },
                    { new Guid("748423f9-1fe3-4f78-89f9-c96d5f5f6332"), 60, 57, "57-60" },
                    { new Guid("782b4f7a-7f42-454d-805f-b357a8375a3d"), 8, 5, "5-8" },
                    { new Guid("7b453bc8-588b-437d-9c64-73d8084c2a15"), 28, 25, "25-28" },
                    { new Guid("86083477-3bde-4250-9785-2f71a340da01"), 64, 61, "61-64" },
                    { new Guid("a96d62b3-08e9-47be-80dd-41158c1655b0"), 20, 17, "17-20" },
                    { new Guid("b14a8a7d-6796-45ed-9887-8e819fb58944"), 32, 29, "29-32" },
                    { new Guid("b593f309-8bf1-4832-ba6e-45812b9af0bd"), 40, 37, "37-40" },
                    { new Guid("ca5e72b1-67e7-4747-9a5f-30528a923ef4"), 52, 49, "49-52" },
                    { new Guid("ca827d58-c1a1-4d3a-814a-4e486cf92edf"), 48, 45, "45-48" },
                    { new Guid("d464541e-f748-444b-8e93-1637d736c65c"), 96, 93, "93-96" },
                    { new Guid("da548145-08e3-405a-9eda-7cfa12fe42c6"), 68, 65, "65-68" },
                    { new Guid("f8d0f977-bdd3-4d79-9ac0-13d366bce27a"), 88, 85, "85-88" }
                });

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 1,
                column: "Id",
                value: new Guid("c2fe3a4a-1bf4-4485-b508-e50b94a1f7aa"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 2,
                column: "Id",
                value: new Guid("4720d9be-5449-4a49-ba8e-b5f7248f452b"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 3,
                column: "Id",
                value: new Guid("766a3ef0-512c-4ef4-83ce-76cb3dbc77ec"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 4,
                column: "Id",
                value: new Guid("b5c6950f-1d6e-473b-b7fe-8eb3f0bdd5f3"));

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("5e3b5ce8-8962-4968-9349-a37b8347ed7a"), 2 },
                    { new Guid("8aec3c85-ab92-4e7a-939d-01367768973b"), 3 },
                    { new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("0e4337b3-a9cc-4ad6-b0ac-41329a777ad6"), "HoldingForTournament" },
                    { new Guid("15c33302-85bc-496f-9d89-9c1603d7b2da"), "Active" },
                    { new Guid("4d973d33-4a6e-4d90-9ae9-eedbfc74cb77"), "Cancelled" },
                    { new Guid("6d6dd5bf-c543-4304-93a9-dad6079dd70a"), "Inactive" },
                    { new Guid("76ef0552-65f5-4737-a94b-0c06a5941c61"), "Suspended" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("50cbdb8e-0312-4d98-906d-813e6cd4f83c"), "Open" },
                    { new Guid("b5f3f47a-a5c4-4a64-96c1-f332f4717693"), "Cancelled" },
                    { new Guid("e6ff1677-b60e-4177-8961-f9bdf69aa7aa"), "Active" },
                    { new Guid("ee20eed9-b30d-4e04-8b59-ddcd6e385f4b"), "Completed" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("15ac2e9f-f66b-4d10-bc27-8a5e1f21164e"), "10000-10099", 10099, 10000 },
                    { new Guid("22105489-edde-4fb4-9fa3-02b88939fc88"), "10700-10799", 10799, 10700 },
                    { new Guid("3f0d6061-2076-4e8e-8806-a55df553f061"), "10200-10299", 10299, 10200 },
                    { new Guid("69c5bdd5-32ce-4d6d-aa8e-2738880c28be"), "11100-11199", 11199, 11100 },
                    { new Guid("6ceb8b72-6ac9-46e9-a027-4d51a6fbeae4"), "10400-10499", 10499, 10400 },
                    { new Guid("7819feba-c427-44c9-998e-d43775d1db3a"), "10100-10199", 10199, 10100 },
                    { new Guid("94016109-e097-433d-99e5-8c0fabb969cf"), "10300-10399", 10399, 10300 },
                    { new Guid("9cfd8a1e-b24c-4ce7-81c4-db537f54685d"), "10500-10599", 10599, 10500 },
                    { new Guid("c0977ab7-fe1e-43a1-b60e-5b98abb3e39c"), "10800-10899", 10899, 10800 },
                    { new Guid("d93c9cb6-e47e-489e-b4f7-0b1eb77e699e"), "10900-10999", 10999, 10900 },
                    { new Guid("d9c7df4a-c10c-4abe-85d8-e6f815f22fa4"), "11000-11099", 11099, 11000 },
                    { new Guid("f3405517-089b-42e1-b23c-a8e21f282c8d"), "10600-10699", 10699, 10600 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("260deeb4-dd32-437f-be07-c6517aa58add"), new Guid("3ea0c0d8-e856-4462-8039-91891290c19b"), new Guid("3f0d6061-2076-4e8e-8806-a55df553f061") },
                    { new Guid("47c107ca-9721-431b-92f7-e9449f54038f"), new Guid("782b4f7a-7f42-454d-805f-b357a8375a3d"), new Guid("15ac2e9f-f66b-4d10-bc27-8a5e1f21164e") },
                    { new Guid("95da1783-c1b7-461e-8b42-5e055aa8e98b"), new Guid("49fe9471-2d10-4c8f-8c7f-ba8829047ef7"), new Guid("7819feba-c427-44c9-998e-d43775d1db3a") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, 1 },
                    { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, 0 },
                    { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, 0 },
                    { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, 0 },
                    { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, 0 },
                    { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, 0 },
                    { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, 0 },
                    { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, 0 },
                    { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, 0 },
                    { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, 0 },
                    { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, 0 },
                    { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, 1 },
                    { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, 0 },
                    { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, 0 },
                    { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, 0 },
                    { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, 0 },
                    { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, 0 },
                    { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, 0 },
                    { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, 0 },
                    { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, 0 },
                    { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, 0 },
                    { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, 0 },
                    { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, 1 },
                    { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, 0 },
                    { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, 0 },
                    { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, 0 },
                    { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, 0 },
                    { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, 0 },
                    { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, 0 },
                    { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, 0 },
                    { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, 0 },
                    { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, 0 },
                    { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, 0 },
                    { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, 1 },
                    { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, 0 },
                    { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, 0 },
                    { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, 0 },
                    { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, 0 },
                    { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, 0 },
                    { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, 0 },
                    { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, 0 },
                    { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, 0 },
                    { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, 0 },
                    { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, 0 },
                    { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, 1 },
                    { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, 0 },
                    { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, 0 },
                    { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, 0 },
                    { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, 0 },
                    { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, 0 },
                    { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, 0 },
                    { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, 0 },
                    { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, 0 },
                    { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, 0 },
                    { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, 0 },
                    { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, 1 },
                    { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, 0 },
                    { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, 0 },
                    { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, 0 },
                    { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, 0 },
                    { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, 0 },
                    { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, 0 },
                    { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, 0 },
                    { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, 0 },
                    { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, 0 },
                    { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, 0 },
                    { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, 1 },
                    { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, 0 },
                    { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, 0 },
                    { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, 0 },
                    { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, 0 },
                    { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, 0 },
                    { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, 0 },
                    { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, 0 },
                    { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, 0 },
                    { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, 0 },
                    { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, 0 },
                    { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, 1 },
                    { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, 0 },
                    { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, 0 },
                    { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, 0 },
                    { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, 0 },
                    { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, 0 },
                    { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, 0 },
                    { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, 0 },
                    { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, 0 },
                    { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, 0 },
                    { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, 0 },
                    { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, 1 },
                    { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, 0 },
                    { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, 0 },
                    { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, 0 },
                    { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, 0 },
                    { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, 0 },
                    { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, 0 },
                    { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, 0 },
                    { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, 0 },
                    { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, 0 },
                    { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, 0 },
                    { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("0b38ca2e-0319-4960-bf89-cd67072b17d0"), 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, "1" },
                    { new Guid("1428d0bd-3f03-41b1-b814-6ff3e166f202"), 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, "1" },
                    { new Guid("264a4dc8-3bb7-47e7-b81a-0f6a8e34437a"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, "1" },
                    { new Guid("296a54f1-1fa2-488c-8d26-b4324d255159"), 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, "1" },
                    { new Guid("4d72fdbf-8fc6-49d7-a945-33c76374e669"), 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, "1" },
                    { new Guid("551d9306-d3b3-4c74-85ff-de75a5d71574"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, "1" },
                    { new Guid("5b1e8227-9165-467d-8792-cc60805a39f9"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5, "1" },
                    { new Guid("6054a70d-5761-44a0-b4ed-a3501a018dc6"), 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, "1" },
                    { new Guid("6c919cb9-bd22-4fa5-a4b1-004834969bb6"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, "1" },
                    { new Guid("7a935242-fe1e-4e5c-abda-a95197812bf7"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, "1" },
                    { new Guid("8475ddb8-7e69-44e8-98e9-2870a76f84e3"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8, "1" },
                    { new Guid("966684be-0a9c-46d8-b331-80d8d3ba0f08"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, "1" },
                    { new Guid("9cb55ca8-53a8-4e83-af4b-ed5ea3b81d24"), 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7, "1" },
                    { new Guid("a67bbf7e-5592-4422-b6ab-60808d2764e8"), 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4, "1" },
                    { new Guid("b88da154-8d7e-401f-877c-d0284b872879"), 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6, "1" },
                    { new Guid("c1e0f9a0-ad32-4c01-85a2-af5d80a8f171"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0, "1" },
                    { new Guid("d1fb2b99-5af1-4d24-a63f-0d6e6fa27f26"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9, "1" },
                    { new Guid("d9e171fe-9011-4938-9cc0-b42f76fc35d8"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2, "1" },
                    { new Guid("e85453b0-62ac-4a4e-ada4-0ac2d586f794"), 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1, "1" },
                    { new Guid("f4ad538f-5a15-42ef-bace-d92d4257e7ad"), 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "DifficultyId", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("2e95349a-e86c-4f84-9fd7-de36ba84ef7f"), 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), false, 0, 10, new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("4a56cddc-5207-486a-909d-7aa2a781d37d"), new Guid("47c107ca-9721-431b-92f7-e9449f54038f"), new DateTime(2026, 4, 28, 14, 5, 46, 878, DateTimeKind.Local).AddTicks(156), new DateTime(2026, 5, 12, 14, 5, 46, 878, DateTimeKind.Local).AddTicks(169), 10, 70m, new DateTime(2026, 4, 28, 14, 5, 46, 878, DateTimeKind.Local).AddTicks(166), 0, new Guid("e6ff1677-b60e-4177-8961-f9bdf69aa7aa") },
                    { new Guid("5b469143-1118-4e7a-997f-dfbc1ba3f346"), new Guid("47c107ca-9721-431b-92f7-e9449f54038f"), new DateTime(2026, 4, 28, 14, 5, 46, 878, DateTimeKind.Local).AddTicks(174), new DateTime(2026, 5, 12, 14, 5, 46, 878, DateTimeKind.Local).AddTicks(178), 10, 70m, new DateTime(2026, 4, 28, 14, 5, 46, 878, DateTimeKind.Local).AddTicks(176), 0, new Guid("e6ff1677-b60e-4177-8961-f9bdf69aa7aa") },
                    { new Guid("d85e6fc7-4b45-4203-9e63-32f365678b1a"), new Guid("260deeb4-dd32-437f-be07-c6517aa58add"), new DateTime(2026, 4, 28, 14, 5, 46, 874, DateTimeKind.Local).AddTicks(1225), new DateTime(2026, 5, 12, 14, 5, 46, 877, DateTimeKind.Local).AddTicks(8617), 10, 0m, new DateTime(2026, 4, 28, 14, 5, 46, 877, DateTimeKind.Local).AddTicks(7962), 0, new Guid("e6ff1677-b60e-4177-8961-f9bdf69aa7aa") }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("4d12e950-6cc7-46b9-ae65-cbe2c7a1840f"), 26, new Guid("7b453bc8-588b-437d-9c64-73d8084c2a15"), new Guid("260deeb4-dd32-437f-be07-c6517aa58add"), new DateOnly(2000, 1, 1), 0, "alpha@test.com", null, 4, new Guid("d85e6fc7-4b45-4203-9e63-32f365678b1a"), "Alpha", 90210, new Guid("3f0d6061-2076-4e8e-8806-a55df553f061"), "YxhVOJnarilBcYwCUIru6TivGhw=" },
                    { new Guid("a339ae75-faf4-4ab9-9b10-88ba40b13de1"), 15, new Guid("49fe9471-2d10-4c8f-8c7f-ba8829047ef7"), new Guid("260deeb4-dd32-437f-be07-c6517aa58add"), new DateOnly(2010, 5, 1), 0, "bravo@test.com", null, 1, new Guid("d85e6fc7-4b45-4203-9e63-32f365678b1a"), "Bravo", 15000, new Guid("15ac2e9f-f66b-4d10-bc27-8a5e1f21164e"), "hashed" },
                    { new Guid("b2c47965-af33-4833-8299-c965b45d0c00"), 40, new Guid("076cad3f-465e-4e1a-812a-62e3017acf12"), new Guid("260deeb4-dd32-437f-be07-c6517aa58add"), new DateOnly(1985, 10, 1), 0, "charlie@test.com", null, 2, new Guid("d85e6fc7-4b45-4203-9e63-32f365678b1a"), "Charlie", 10001, new Guid("7819feba-c427-44c9-998e-d43775d1db3a"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("1cce8ffc-6748-4323-926c-e92c3d9175fe"), 45m, 1, new Guid("d85e6fc7-4b45-4203-9e63-32f365678b1a") },
                    { new Guid("8aca7457-e201-4f4c-948f-d2fb5da8edfd"), 5m, 3, new Guid("d85e6fc7-4b45-4203-9e63-32f365678b1a") },
                    { new Guid("94dfddd1-b89b-48b2-91a3-d1473381af24"), 10m, 2, new Guid("d85e6fc7-4b45-4203-9e63-32f365678b1a") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "CurrentScore", "DifficultyId", "FilledCells", "IsActive", "MarkedCells", "Mistakes", "PlayerId", "PuzzleId" },
                values: new object[] { new Guid("885258cd-4b7f-4526-94de-52c4c2698b50"), 0, 1, "", true, "", 0, new Guid("4d12e950-6cc7-46b9-ae65-cbe2c7a1840f"), new Guid("2e95349a-e86c-4f84-9fd7-de36ba84ef7f") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("f832443c-a980-4707-a6f1-8bab5b365b32"), true, new DateTime(2026, 4, 28, 19, 5, 46, 957, DateTimeKind.Utc).AddTicks(7799), null, null, new Guid("4d12e950-6cc7-46b9-ae65-cbe2c7a1840f"), new DateTime(2026, 3, 28, 14, 5, 46, 957, DateTimeKind.Local).AddTicks(9070), new Guid("15c33302-85bc-496f-9d89-9c1603d7b2da") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("350f75ee-13db-442c-9065-87b6f244da3b"), false, new DateTime(2026, 4, 28, 14, 5, 46, 970, DateTimeKind.Local).AddTicks(455), new Guid("4d12e950-6cc7-46b9-ae65-cbe2c7a1840f"), new Guid("2e95349a-e86c-4f84-9fd7-de36ba84ef7f"), new DateTime(2026, 4, 28, 14, 0, 46, 969, DateTimeKind.Local).AddTicks(9782) });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("d330d587-d29c-495a-8cff-5b4b9d0a5227"), 50.0, new DateTime(2026, 4, 28, 14, 5, 46, 955, DateTimeKind.Local).AddTicks(1380), 200.0, 10.0, new Guid("a339ae75-faf4-4ab9-9b10-88ba40b13de1") },
                    { new Guid("dfcc1234-080d-4572-bda2-7a1b172f0da1"), 100.0, new DateTime(2026, 4, 28, 14, 5, 46, 955, DateTimeKind.Local).AddTicks(712), 500.0, 20.0, new Guid("4d12e950-6cc7-46b9-ae65-cbe2c7a1840f") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzleStorages_PlayerId_DifficultyId",
                table: "tblPuzzleStorages",
                columns: new[] { "PlayerId", "DifficultyId" },
                unique: true,
                filter: "[IsActive] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tblPuzzleStorages_PlayerId_DifficultyId",
                table: "tblPuzzleStorages");

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("02f26b53-4f79-4419-9cbe-a39822d17c17"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("12fe454a-896d-4e5c-bc18-2001486cd773"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("20267942-f10a-4cbb-957d-49ace6006df8"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("27ded111-4152-4457-96e2-904c67415146"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("39425327-d4ee-452b-aa02-da1f1d59c932"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4231cdee-61d3-4e44-a57e-d3e58a86096e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("490d8863-0a3c-48cc-a392-f35782ae4872"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("65a30031-26f6-471f-97ba-20bd72a1a16b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6c804b70-71d7-4ea2-88ee-838896b8dee0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6ef7033a-72f5-4f92-bed3-173c9abc31d8"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("748423f9-1fe3-4f78-89f9-c96d5f5f6332"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("86083477-3bde-4250-9785-2f71a340da01"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a96d62b3-08e9-47be-80dd-41158c1655b0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b14a8a7d-6796-45ed-9887-8e819fb58944"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b593f309-8bf1-4832-ba6e-45812b9af0bd"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ca5e72b1-67e7-4747-9a5f-30528a923ef4"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ca827d58-c1a1-4d3a-814a-4e486cf92edf"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d464541e-f748-444b-8e93-1637d736c65c"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("da548145-08e3-405a-9eda-7cfa12fe42c6"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f8d0f977-bdd3-4d79-9ac0-13d366bce27a"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("95da1783-c1b7-461e-8b42-5e055aa8e98b"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("0b38ca2e-0319-4960-bf89-cd67072b17d0"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("1428d0bd-3f03-41b1-b814-6ff3e166f202"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("264a4dc8-3bb7-47e7-b81a-0f6a8e34437a"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("296a54f1-1fa2-488c-8d26-b4324d255159"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("4d72fdbf-8fc6-49d7-a945-33c76374e669"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("551d9306-d3b3-4c74-85ff-de75a5d71574"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5b1e8227-9165-467d-8792-cc60805a39f9"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6054a70d-5761-44a0-b4ed-a3501a018dc6"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6c919cb9-bd22-4fa5-a4b1-004834969bb6"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("7a935242-fe1e-4e5c-abda-a95197812bf7"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8475ddb8-7e69-44e8-98e9-2870a76f84e3"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("966684be-0a9c-46d8-b331-80d8d3ba0f08"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("9cb55ca8-53a8-4e83-af4b-ed5ea3b81d24"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("a67bbf7e-5592-4422-b6ab-60808d2764e8"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("b88da154-8d7e-401f-877c-d0284b872879"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("c1e0f9a0-ad32-4c01-85a2-af5d80a8f171"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d1fb2b99-5af1-4d24-a63f-0d6e6fa27f26"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d9e171fe-9011-4938-9cc0-b42f76fc35d8"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e85453b0-62ac-4a4e-ada4-0ac2d586f794"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("f4ad538f-5a15-42ef-bace-d92d4257e7ad"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("5e3b5ce8-8962-4968-9349-a37b8347ed7a"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("8aec3c85-ab92-4e7a-939d-01367768973b"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("b2c47965-af33-4833-8299-c965b45d0c00"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("1cce8ffc-6748-4323-926c-e92c3d9175fe"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("8aca7457-e201-4f4c-948f-d2fb5da8edfd"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("94dfddd1-b89b-48b2-91a3-d1473381af24"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("885258cd-4b7f-4526-94de-52c4c2698b50"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("0e4337b3-a9cc-4ad6-b0ac-41329a777ad6"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("4d973d33-4a6e-4d90-9ae9-eedbfc74cb77"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("6d6dd5bf-c543-4304-93a9-dad6079dd70a"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("76ef0552-65f5-4737-a94b-0c06a5941c61"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("f832443c-a980-4707-a6f1-8bab5b365b32"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("350f75ee-13db-442c-9065-87b6f244da3b"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("50cbdb8e-0312-4d98-906d-813e6cd4f83c"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("b5f3f47a-a5c4-4a64-96c1-f332f4717693"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("ee20eed9-b30d-4e04-8b59-ddcd6e385f4b"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("4a56cddc-5207-486a-909d-7aa2a781d37d"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("5b469143-1118-4e7a-997f-dfbc1ba3f346"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("d330d587-d29c-495a-8cff-5b4b9d0a5227"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("dfcc1234-080d-4572-bda2-7a1b172f0da1"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("22105489-edde-4fb4-9fa3-02b88939fc88"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("69c5bdd5-32ce-4d6d-aa8e-2738880c28be"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6ceb8b72-6ac9-46e9-a027-4d51a6fbeae4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("94016109-e097-433d-99e5-8c0fabb969cf"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9cfd8a1e-b24c-4ce7-81c4-db537f54685d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c0977ab7-fe1e-43a1-b60e-5b98abb3e39c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d93c9cb6-e47e-489e-b4f7-0b1eb77e699e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d9c7df4a-c10c-4abe-85d8-e6f815f22fa4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f3405517-089b-42e1-b23c-a8e21f282c8d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("076cad3f-465e-4e1a-812a-62e3017acf12"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("47c107ca-9721-431b-92f7-e9449f54038f"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("4d12e950-6cc7-46b9-ae65-cbe2c7a1840f"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("a339ae75-faf4-4ab9-9b10-88ba40b13de1"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("2e95349a-e86c-4f84-9fd7-de36ba84ef7f"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("15c33302-85bc-496f-9d89-9c1603d7b2da"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7819feba-c427-44c9-998e-d43775d1db3a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("49fe9471-2d10-4c8f-8c7f-ba8829047ef7"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("782b4f7a-7f42-454d-805f-b357a8375a3d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7b453bc8-588b-437d-9c64-73d8084c2a15"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("8e0f3d19-b4fc-4709-90c1-01c1ce96198c"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("d85e6fc7-4b45-4203-9e63-32f365678b1a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("15ac2e9f-f66b-4d10-bc27-8a5e1f21164e"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("260deeb4-dd32-437f-be07-c6517aa58add"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("e6ff1677-b60e-4177-8961-f9bdf69aa7aa"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3ea0c0d8-e856-4462-8039-91891290c19b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3f0d6061-2076-4e8e-8806-a55df553f061"));

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("1b476a39-ea8d-41bc-ad0a-467883fd8f9b"), 56, 53, "53-56" },
                    { new Guid("1bc4bac9-0caa-4a84-b729-d4db99be02d3"), 88, 85, "85-88" },
                    { new Guid("210401b2-db3c-43d1-b1de-9a14e3353911"), 64, 61, "61-64" },
                    { new Guid("29b4ae23-6ccf-4d2b-82cc-dd2b1dc8a723"), 72, 69, "69-72" },
                    { new Guid("4087c18b-3f47-45ee-ac07-3d3a8a46494a"), 32, 29, "29-32" },
                    { new Guid("49a68570-bc7c-4e92-a10a-7d47eb6d3fb3"), 52, 49, "49-52" },
                    { new Guid("4a6d67bf-8b7b-4a37-8df9-bade9b901d6e"), 60, 57, "57-60" },
                    { new Guid("50bddd63-3ffc-4d1e-9dcf-ac05b82f56a3"), 8, 5, "5-8" },
                    { new Guid("56e23754-839c-45f3-bb36-f1ea950010f1"), 44, 41, "41-44" },
                    { new Guid("59f75471-ed48-448a-82b1-57a17758b3fe"), 96, 93, "93-96" },
                    { new Guid("5e885591-65c9-41d0-bc5c-76ef5d1c0f8d"), 92, 89, "89-92" },
                    { new Guid("693021cc-ef38-4048-8a13-fc92da8f1d9d"), 100, 97, "97-100" },
                    { new Guid("6ed4c12d-fac9-4460-a1ec-2e674b752202"), 20, 17, "17-20" },
                    { new Guid("717138e1-f0a1-486c-ba99-7675044c6be0"), 40, 37, "37-40" },
                    { new Guid("86de3a47-362d-4099-a2fc-114992d39e12"), 84, 81, "81-84" },
                    { new Guid("8e88a2f7-88f4-45b1-a762-2581af1e7c28"), 24, 21, "21-24" },
                    { new Guid("8ebea95b-d54f-4c07-9b96-92f116fd31b6"), 4, 0, "0-4" },
                    { new Guid("94f8dfcd-df3f-4f76-bd19-558984ccacf1"), 36, 33, "33-36" },
                    { new Guid("98328a39-0905-4918-8f9f-43e55c34b572"), 80, 77, "77-80" },
                    { new Guid("a38285de-fff1-48ec-b1ca-26d17eb95c7b"), 48, 45, "45-48" },
                    { new Guid("c353be9f-aac5-495b-aa91-52fbbe25cc1e"), 16, 13, "13-16" },
                    { new Guid("c4587b71-ca6f-44fc-802e-a895a933240f"), 12, 9, "9-12" },
                    { new Guid("c6cb359e-a413-438e-8d13-6b4fb9d2daa3"), 68, 65, "65-68" },
                    { new Guid("eec8d303-3b27-483e-9f7b-4d1054511d25"), 76, 73, "73-76" },
                    { new Guid("eed1ec5b-4290-41ca-8c4b-4dd1a79e3e32"), 28, 25, "25-28" }
                });

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 1,
                column: "Id",
                value: new Guid("b66ceda5-ba26-4957-b745-7da9b3a8a631"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 2,
                column: "Id",
                value: new Guid("adcd99cc-0eca-4c56-9b64-d7a87de6df42"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 3,
                column: "Id",
                value: new Guid("6d2524eb-8493-49d9-afa1-515979c82359"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 4,
                column: "Id",
                value: new Guid("8a7a63cf-1da4-45ed-9874-8e25c26ca631"));

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("1bd796be-5ba9-47ca-9a86-86d0e537d4d3"), 2 },
                    { new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1 },
                    { new Guid("fedbb077-dd5f-46c6-a5e1-071186073f82"), 3 }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("06f00044-4b1b-4a43-a656-6a09da4e63ab"), "Active" },
                    { new Guid("0d00d81a-c641-47f8-a4ca-6b81324394cc"), "Inactive" },
                    { new Guid("2c6970ad-4bee-4a40-b58b-44aab3b4e2b0"), "HoldingForTournament" },
                    { new Guid("3c31eb02-0c2d-45c0-9604-8cca8b4b8f84"), "Cancelled" },
                    { new Guid("73afdbfc-bc1f-4952-b06e-024875af41b8"), "Suspended" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("90818d81-c080-46f7-9765-4df42714b873"), "Completed" },
                    { new Guid("a59ec3cd-a26f-4166-9686-d46443927940"), "Cancelled" },
                    { new Guid("bbd02957-d906-4e6a-8832-a295df7fefe9"), "Active" },
                    { new Guid("e2ebd152-3f74-4ea8-ac84-8615fec05dbb"), "Open" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("0846e555-7632-4afa-a38b-e3569ade975e"), "11000-11099", 11099, 11000 },
                    { new Guid("17b50d2b-3d3e-4389-b8ed-74c5692d0bb3"), "10600-10699", 10699, 10600 },
                    { new Guid("2594fbdf-c3a3-435f-8efe-431ca8f3594e"), "10100-10199", 10199, 10100 },
                    { new Guid("2d1ab889-ecaa-4a48-bb77-1a7874c54618"), "11100-11199", 11199, 11100 },
                    { new Guid("713d18ee-d477-45ed-8a0e-b5e8eb28ebae"), "10900-10999", 10999, 10900 },
                    { new Guid("9717944f-487f-4c1a-b482-15cbe8562791"), "10000-10099", 10099, 10000 },
                    { new Guid("b6218619-c0da-4e18-86d6-e79ba33e56c4"), "10400-10499", 10499, 10400 },
                    { new Guid("b929894c-c33a-4942-8142-b90af08a7f61"), "10700-10799", 10799, 10700 },
                    { new Guid("bdbe571e-1343-45c5-903a-52a964f9c7cc"), "10200-10299", 10299, 10200 },
                    { new Guid("d1bc8f27-9708-4ff3-96d7-1e83dfaba47c"), "10300-10399", 10399, 10300 },
                    { new Guid("e7eea1b3-aad2-4b95-b09c-6e624b2aec21"), "10500-10599", 10599, 10500 },
                    { new Guid("ee2a1fe6-126f-40a4-9e4c-f4da83d7bb30"), "10800-10899", 10899, 10800 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("585226fc-38d5-4d31-af03-1101a24fa151"), new Guid("c353be9f-aac5-495b-aa91-52fbbe25cc1e"), new Guid("2594fbdf-c3a3-435f-8efe-431ca8f3594e") },
                    { new Guid("a62a66b7-e8df-4513-9b89-a9f5865eda89"), new Guid("c4587b71-ca6f-44fc-802e-a895a933240f"), new Guid("bdbe571e-1343-45c5-903a-52a964f9c7cc") },
                    { new Guid("cde68e64-376a-4b56-94be-de6bc768a946"), new Guid("50bddd63-3ffc-4d1e-9dcf-ac05b82f56a3"), new Guid("9717944f-487f-4c1a-b482-15cbe8562791") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, 1 },
                    { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, 0 },
                    { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, 0 },
                    { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, 0 },
                    { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, 0 },
                    { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, 0 },
                    { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, 0 },
                    { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, 0 },
                    { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, 0 },
                    { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, 0 },
                    { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, 0 },
                    { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, 1 },
                    { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, 0 },
                    { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, 0 },
                    { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, 0 },
                    { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, 0 },
                    { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, 0 },
                    { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, 0 },
                    { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, 0 },
                    { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, 0 },
                    { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, 0 },
                    { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, 0 },
                    { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, 1 },
                    { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, 0 },
                    { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, 0 },
                    { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, 0 },
                    { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, 0 },
                    { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, 0 },
                    { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, 0 },
                    { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, 0 },
                    { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, 0 },
                    { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, 0 },
                    { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, 0 },
                    { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, 1 },
                    { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, 0 },
                    { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, 0 },
                    { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, 0 },
                    { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, 0 },
                    { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, 0 },
                    { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, 0 },
                    { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, 0 },
                    { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, 0 },
                    { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, 0 },
                    { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, 0 },
                    { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, 1 },
                    { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, 0 },
                    { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, 0 },
                    { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, 0 },
                    { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, 0 },
                    { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, 0 },
                    { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, 0 },
                    { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, 0 },
                    { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, 0 },
                    { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, 0 },
                    { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, 0 },
                    { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, 1 },
                    { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, 0 },
                    { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, 0 },
                    { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, 0 },
                    { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, 0 },
                    { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, 0 },
                    { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, 0 },
                    { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, 0 },
                    { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, 0 },
                    { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, 0 },
                    { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, 0 },
                    { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, 1 },
                    { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, 0 },
                    { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, 0 },
                    { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, 0 },
                    { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, 0 },
                    { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, 0 },
                    { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, 0 },
                    { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, 0 },
                    { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, 0 },
                    { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, 0 },
                    { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, 0 },
                    { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, 1 },
                    { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, 0 },
                    { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, 0 },
                    { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, 0 },
                    { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, 0 },
                    { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, 0 },
                    { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, 0 },
                    { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, 0 },
                    { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, 0 },
                    { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, 0 },
                    { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, 0 },
                    { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, 1 },
                    { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, 0 },
                    { 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, 0 },
                    { 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, 0 },
                    { 2, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, 0 },
                    { 3, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, 0 },
                    { 4, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, 0 },
                    { 5, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, 0 },
                    { 6, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, 0 },
                    { 7, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, 0 },
                    { 8, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, 0 },
                    { 9, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("06201a2d-0f65-4cb4-ae7b-b4312f16a20e"), 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, "1" },
                    { new Guid("09e8a2f2-fba3-49d2-a34a-193e8d538418"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, "1" },
                    { new Guid("1ba95f1b-d890-4ec7-b69f-abcfb04d1854"), 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, "1" },
                    { new Guid("3f6b6bcf-e89c-41b8-9b89-75b3d04f90e9"), 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, "1" },
                    { new Guid("4f9aac42-21d8-4aa3-9747-70380fc14196"), 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, "1" },
                    { new Guid("54ba89ed-e072-44db-9612-24d1f652e778"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 3, "1" },
                    { new Guid("649f6387-fbd5-4b5c-97af-f68199d3f44f"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, "1" },
                    { new Guid("6b8d7c16-8c1e-4147-beda-bcdc52672161"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 6, "1" },
                    { new Guid("6cad696e-11d5-4ca1-a768-08cc98bf475b"), 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 8, "1" },
                    { new Guid("6cdb8161-e1b8-4be7-b90d-af4455ed20f6"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, "1" },
                    { new Guid("8077b3c7-c14e-4c88-9474-d3f24f30b2d7"), 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, "1" },
                    { new Guid("9bbdf6b4-b51b-4ea5-8901-168b23244909"), 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 9, "1" },
                    { new Guid("a812d544-5fb3-46c3-88fe-54ae206609a7"), 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 0, "1" },
                    { new Guid("b43fb154-c0a4-4093-8022-23d223281a22"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, "1" },
                    { new Guid("d96f0e18-ce4d-4469-91d2-e642393e210d"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, "1" },
                    { new Guid("e6a579b1-71d8-4159-87da-ad265203794d"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 1, "1" },
                    { new Guid("ebb7df9f-fa69-4f74-8a19-88f8964a5414"), 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 5, "1" },
                    { new Guid("f04e49f5-3242-49a1-9031-acbb1ca1c5eb"), 0, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 7, "1" },
                    { new Guid("f40a9078-0d9e-40b8-98fd-70e69cb682c9"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 2, "1" },
                    { new Guid("f8084592-e012-4c8f-b3ec-7ccc22560d06"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), 4, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "DifficultyId", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("6884688a-45bc-4b59-a054-6902e818186c"), 1, new Guid("8993a16a-dbf6-43df-8e3d-7f9152a8dfbf"), false, 0, 10, new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("03b038b2-de86-4d03-8a77-20c77b44025f"), new Guid("cde68e64-376a-4b56-94be-de6bc768a946"), new DateTime(2026, 4, 28, 13, 25, 1, 671, DateTimeKind.Local).AddTicks(4287), new DateTime(2026, 5, 12, 13, 25, 1, 671, DateTimeKind.Local).AddTicks(4299), 10, 70m, new DateTime(2026, 4, 28, 13, 25, 1, 671, DateTimeKind.Local).AddTicks(4297), 0, new Guid("bbd02957-d906-4e6a-8832-a295df7fefe9") },
                    { new Guid("a3706f8f-c291-4266-b9f6-87003d561d91"), new Guid("a62a66b7-e8df-4513-9b89-a9f5865eda89"), new DateTime(2026, 4, 28, 13, 25, 1, 668, DateTimeKind.Local).AddTicks(548), new DateTime(2026, 5, 12, 13, 25, 1, 671, DateTimeKind.Local).AddTicks(2952), 10, 0m, new DateTime(2026, 4, 28, 13, 25, 1, 671, DateTimeKind.Local).AddTicks(2374), 0, new Guid("bbd02957-d906-4e6a-8832-a295df7fefe9") },
                    { new Guid("d57cd8b8-ecb0-47de-b573-bc4ad7ee27cf"), new Guid("cde68e64-376a-4b56-94be-de6bc768a946"), new DateTime(2026, 4, 28, 13, 25, 1, 671, DateTimeKind.Local).AddTicks(4304), new DateTime(2026, 5, 12, 13, 25, 1, 671, DateTimeKind.Local).AddTicks(4308), 10, 70m, new DateTime(2026, 4, 28, 13, 25, 1, 671, DateTimeKind.Local).AddTicks(4306), 0, new Guid("bbd02957-d906-4e6a-8832-a295df7fefe9") }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("0055384e-c589-4c87-bc9e-168b693c9612"), 40, new Guid("8e88a2f7-88f4-45b1-a762-2581af1e7c28"), new Guid("a62a66b7-e8df-4513-9b89-a9f5865eda89"), new DateOnly(1985, 10, 1), 0, "charlie@test.com", null, 2, new Guid("a3706f8f-c291-4266-b9f6-87003d561d91"), "Charlie", 10001, new Guid("2594fbdf-c3a3-435f-8efe-431ca8f3594e"), "hashed" },
                    { new Guid("d3319d6a-0427-4621-bfc5-5aeb9f1a6f55"), 26, new Guid("eed1ec5b-4290-41ca-8c4b-4dd1a79e3e32"), new Guid("a62a66b7-e8df-4513-9b89-a9f5865eda89"), new DateOnly(2000, 1, 1), 0, "alpha@test.com", null, 4, new Guid("a3706f8f-c291-4266-b9f6-87003d561d91"), "Alpha", 90210, new Guid("bdbe571e-1343-45c5-903a-52a964f9c7cc"), "YxhVOJnarilBcYwCUIru6TivGhw=" },
                    { new Guid("ee17aeaf-0abd-4eef-9384-92fee75b4792"), 15, new Guid("c353be9f-aac5-495b-aa91-52fbbe25cc1e"), new Guid("a62a66b7-e8df-4513-9b89-a9f5865eda89"), new DateOnly(2010, 5, 1), 0, "bravo@test.com", null, 1, new Guid("a3706f8f-c291-4266-b9f6-87003d561d91"), "Bravo", 15000, new Guid("9717944f-487f-4c1a-b482-15cbe8562791"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("3594dc63-59f0-449d-bb73-8e45a2d68936"), 45m, 1, new Guid("a3706f8f-c291-4266-b9f6-87003d561d91") },
                    { new Guid("87123ddd-7b7b-424e-8ea3-28fdeafd3ad3"), 10m, 2, new Guid("a3706f8f-c291-4266-b9f6-87003d561d91") },
                    { new Guid("92b0cc83-088f-495a-9149-9b35e5de61a8"), 5m, 3, new Guid("a3706f8f-c291-4266-b9f6-87003d561d91") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "CurrentScore", "DifficultyId", "FilledCells", "IsActive", "MarkedCells", "Mistakes", "PlayerId", "PuzzleId" },
                values: new object[] { new Guid("3a587b4e-8acb-40f7-a92f-c858ee23cb20"), 0, 1, "", true, "", 0, new Guid("d3319d6a-0427-4621-bfc5-5aeb9f1a6f55"), new Guid("6884688a-45bc-4b59-a054-6902e818186c") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("0a578254-f234-4c4d-bd75-99fd4f81cdf6"), true, new DateTime(2026, 4, 28, 18, 25, 1, 745, DateTimeKind.Utc).AddTicks(7683), null, null, new Guid("d3319d6a-0427-4621-bfc5-5aeb9f1a6f55"), new DateTime(2026, 3, 28, 13, 25, 1, 745, DateTimeKind.Local).AddTicks(8979), new Guid("06f00044-4b1b-4a43-a656-6a09da4e63ab") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("c118102c-1590-4da6-8747-53db4d994e46"), false, new DateTime(2026, 4, 28, 13, 25, 1, 757, DateTimeKind.Local).AddTicks(7652), new Guid("d3319d6a-0427-4621-bfc5-5aeb9f1a6f55"), new Guid("6884688a-45bc-4b59-a054-6902e818186c"), new DateTime(2026, 4, 28, 13, 20, 1, 757, DateTimeKind.Local).AddTicks(6662) });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("2fa507f0-1fb4-42e3-9bad-82cc8c221f0a"), 100.0, new DateTime(2026, 4, 28, 13, 25, 1, 743, DateTimeKind.Local).AddTicks(1118), 500.0, 20.0, new Guid("d3319d6a-0427-4621-bfc5-5aeb9f1a6f55") },
                    { new Guid("9d929a36-bbbb-4cc0-aa68-2528165ffbef"), 50.0, new DateTime(2026, 4, 28, 13, 25, 1, 743, DateTimeKind.Local).AddTicks(1771), 200.0, 10.0, new Guid("ee17aeaf-0abd-4eef-9384-92fee75b4792") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzleStorages_PlayerId_DifficultyId",
                table: "tblPuzzleStorages",
                columns: new[] { "PlayerId", "DifficultyId" },
                unique: true);
        }
    }
}
