using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class ZipcodeAddDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                    { new Guid("15897665-13ec-48c4-870a-64556019f047"), 100, 97, "97-100" },
                    { new Guid("1a8497bc-e48f-459e-b12f-ec4d42d8585e"), 44, 41, "41-44" },
                    { new Guid("301294bc-aff4-4798-a3a2-d0088d478b42"), 48, 45, "45-48" },
                    { new Guid("39125eee-92b3-4cfe-9f27-039070414e05"), 36, 33, "33-36" },
                    { new Guid("411abc9f-ba4d-4ee1-b65b-89b37394d70c"), 96, 93, "93-96" },
                    { new Guid("487ad901-17f7-44ad-a7db-a1c73e5d33fc"), 56, 53, "53-56" },
                    { new Guid("48d7cc4b-5cbc-474f-bc44-4d225c4e141c"), 28, 25, "25-28" },
                    { new Guid("49eb029c-75d9-435b-9550-8c5872386579"), 24, 21, "21-24" },
                    { new Guid("50548269-c0e0-401b-b89a-83cb057ee60f"), 72, 69, "69-72" },
                    { new Guid("52b82d1c-8693-4bc5-8bd2-06db4a518ad6"), 40, 37, "37-40" },
                    { new Guid("6640169f-76e6-48d0-ad8d-073790010099"), 12, 9, "9-12" },
                    { new Guid("787846bd-3930-4421-a6cd-51bc6922c6aa"), 52, 49, "49-52" },
                    { new Guid("871e03cf-1afd-4cd2-a161-01df4905e0b4"), 4, 0, "0-4" },
                    { new Guid("879ee963-918d-4d98-a6ed-ca3c076cfaae"), 16, 13, "13-16" },
                    { new Guid("9278508b-5baf-4ffc-a800-d68d8b632d9a"), 60, 57, "57-60" },
                    { new Guid("9671d03d-b0d4-47e2-8f44-a3f18314e1d6"), 8, 5, "5-8" },
                    { new Guid("972239f3-47ad-4352-9775-87c9c09827e1"), 80, 77, "77-80" },
                    { new Guid("b3c09d40-0eed-43dd-8cd4-84073c694dcf"), 64, 61, "61-64" },
                    { new Guid("bdcc34a3-2f1c-46f4-a986-b56bb8771463"), 76, 73, "73-76" },
                    { new Guid("c36fb907-64cc-44e0-8361-761adc67b90f"), 68, 65, "65-68" },
                    { new Guid("cf2d3bc3-6f3f-45b3-b63b-103c4b356d67"), 84, 81, "81-84" },
                    { new Guid("cf8fad8a-54b8-4ab3-b3f1-074d5fc509fb"), 32, 29, "29-32" },
                    { new Guid("d817d8f0-ad67-43bb-aa93-4adae6dadc95"), 88, 85, "85-88" },
                    { new Guid("e2cacd42-ea74-4bda-a602-311e45139b99"), 92, 89, "89-92" },
                    { new Guid("eefc34d6-c7fa-4f5d-abcf-3e49f4d96acc"), 20, 17, "17-20" }
                });

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 1,
                column: "Id",
                value: new Guid("ff4d8cfd-bfef-4624-b510-7d42e2659fc2"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 2,
                column: "Id",
                value: new Guid("c906d000-714b-46cd-86dc-7febe0e0f709"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 3,
                column: "Id",
                value: new Guid("47933af8-9439-4387-9c36-3118b7c27abe"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 4,
                column: "Id",
                value: new Guid("995eacf6-84db-48d3-baab-643cfa203614"));

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("17bf05da-7ead-4988-a13a-810ba42426b4"), 3 },
                    { new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 },
                    { new Guid("5a0c21e5-604f-40ee-8378-90066f91540d"), 2 }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("74c90c7f-3167-44e5-b5dc-a2ba8c5c8291"), "Active" },
                    { new Guid("933328d8-70d5-41c9-8615-eefdf1881ba3"), "HoldingForTournament" },
                    { new Guid("a065d616-65dd-43d1-9330-b0513a421f11"), "Cancelled" },
                    { new Guid("a14cd32f-93ed-45f4-b8c7-060658de5d15"), "Inactive" },
                    { new Guid("c5b3e207-7c59-404d-9dbd-2fe2d4b20814"), "Suspended" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("7b7363ef-93ea-4609-a641-72df5a37bc25"), "Active" },
                    { new Guid("8fb5f7d6-e92b-43bc-8df7-1a4e15640d5a"), "Completed" },
                    { new Guid("b0b83704-28a3-4c02-81d3-beeb53fb4e69"), "Cancelled" },
                    { new Guid("cd186d52-fc4c-48f8-89a6-96b652f68448"), "Open" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("0288cd1a-6550-4f63-8775-53c449392609"), "81000-81999", 81999, 81000 },
                    { new Guid("089491dc-de52-4f20-be17-a5d1062ed3b9"), "62000-62999", 62999, 62000 },
                    { new Guid("09f4041f-6de0-4f66-8ff8-39f46b6da437"), "97000-97999", 97999, 97000 },
                    { new Guid("0a3aeb49-3dbf-4ae0-a1c2-5c67e54e2af0"), "93000-93999", 93999, 93000 },
                    { new Guid("0bb1fff6-c85c-4408-99ed-9f0e12ab989a"), "18000-18999", 18999, 18000 },
                    { new Guid("0d0016d7-b0ad-481a-8ea0-399503f80782"), "89000-89999", 89999, 89000 },
                    { new Guid("107499c1-f81a-4de5-af9c-79c91c9aa54c"), "14000-14999", 14999, 14000 },
                    { new Guid("12cec77f-c8b5-42df-bb50-7102e1a32ea2"), "35000-35999", 35999, 35000 },
                    { new Guid("1311e3e9-8b2b-4ad5-b0d9-83e2dcccf593"), "59000-59999", 59999, 59000 },
                    { new Guid("1405177e-e575-4359-981f-4212a38a1368"), "38000-38999", 38999, 38000 },
                    { new Guid("142f7147-d60c-4ea4-8e20-f222ebf35d2d"), "09000-09999", 9999, 9000 },
                    { new Guid("15e20133-d8db-436e-8183-4e0403e34910"), "11000-11999", 11999, 11000 },
                    { new Guid("1634d866-a0bf-4b32-a38a-c2378856d09c"), "73000-73999", 73999, 73000 },
                    { new Guid("1a827e32-8465-4748-8c59-0fec2c1b1716"), "42000-42999", 42999, 42000 },
                    { new Guid("1b2f9434-f76e-476e-9cc5-877661a01d66"), "33000-33999", 33999, 33000 },
                    { new Guid("1b4826d1-41cf-44d7-9feb-bce6ef19e43e"), "25000-25999", 25999, 25000 },
                    { new Guid("1b60ea2b-e4dd-4ebb-a946-8bfd54de46c1"), "72000-72999", 72999, 72000 },
                    { new Guid("1ea5c77f-3207-4298-a571-384f5c2cfb4f"), "85000-85999", 85999, 85000 },
                    { new Guid("21f3928f-b168-47e9-870a-0a5db7cf6ea8"), "07000-07999", 7999, 7000 },
                    { new Guid("22c29dfe-dcaa-4ae3-a430-189562bed2b0"), "55000-55999", 55999, 55000 },
                    { new Guid("2b488c42-f1b4-4a32-b7bd-ecc498513606"), "15000-15999", 15999, 15000 },
                    { new Guid("2c2bfc13-e2a4-4482-ad8f-41d1e573ebd6"), "10000-10999", 10999, 10000 },
                    { new Guid("3bb62faf-c4d0-42aa-ac44-38beb0f748ec"), "23000-23999", 23999, 23000 },
                    { new Guid("3bd04668-31a1-4021-9b68-cc0cccb3acb1"), "79000-79999", 79999, 79000 },
                    { new Guid("3f8e5e1c-2a2a-4069-ad0b-f84f4900d03a"), "08000-08999", 8999, 8000 },
                    { new Guid("41e2f385-45a2-4fd2-a665-7a7ef8f48864"), "28000-28999", 28999, 28000 },
                    { new Guid("41f422fc-1562-4382-8eaf-49cc3cce7f96"), "16000-16999", 16999, 16000 },
                    { new Guid("42b7aad5-a01e-408f-8c34-0225e3cac497"), "66000-66999", 66999, 66000 },
                    { new Guid("46b3ef97-0757-4506-9215-846882c6b666"), "27000-27999", 27999, 27000 },
                    { new Guid("4a3336ea-3a80-45f9-b151-84612fd7033c"), "53000-53999", 53999, 53000 },
                    { new Guid("50be1666-3304-4eaf-9ed7-cfb2e67c48c7"), "75000-75999", 75999, 75000 },
                    { new Guid("5185c1ee-2096-4cf7-b9b0-24d512f12056"), "49000-49999", 49999, 49000 },
                    { new Guid("51fb5c88-c9e8-44bd-a33c-f0a9b02f2a0a"), "51000-51999", 51999, 51000 },
                    { new Guid("55dd6373-81f7-476f-8018-6de1223265d3"), "06000-06999", 6999, 6000 },
                    { new Guid("5a3470d2-818d-48ac-8a50-a84c7a34fc83"), "30000-30999", 30999, 30000 },
                    { new Guid("5bd9a458-13bd-4e7a-9d23-9be5132e49dc"), "32000-32999", 32999, 32000 },
                    { new Guid("5d94bc5e-9293-4cbc-a918-e5194405823b"), "87000-87999", 87999, 87000 },
                    { new Guid("5ebcc200-42ca-4d3f-91ca-42c337b489f1"), "74000-74999", 74999, 74000 },
                    { new Guid("6012b840-ac44-4c9a-92f7-6d4cf53b8ad1"), "21000-21999", 21999, 21000 },
                    { new Guid("609e7af6-c180-46fd-8e26-2057245fb85e"), "45000-45999", 45999, 45000 },
                    { new Guid("60b21656-b6c3-4774-b7d6-1abb66ec64ed"), "98000-98999", 98999, 98000 },
                    { new Guid("61e81dfa-dec5-4594-9965-077ed2f7c1b4"), "65000-65999", 65999, 65000 },
                    { new Guid("66433fe1-035b-4998-945d-63e3cbd7b283"), "41000-41999", 41999, 41000 },
                    { new Guid("6aaec371-fc65-42e3-a65e-05b96fd01f5c"), "61000-61999", 61999, 61000 },
                    { new Guid("6cf4dc1e-f85a-43d0-b9a1-a43194f0621b"), "05000-05999", 5999, 5000 },
                    { new Guid("6e2c1e7a-62a0-4275-b93c-90892b5280a7"), "95000-95999", 95999, 95000 },
                    { new Guid("730a07dc-6d00-489e-9614-8f9caa9cc1ba"), "37000-37999", 37999, 37000 },
                    { new Guid("755461c5-40f3-459a-b685-2b582d654bab"), "36000-36999", 36999, 36000 },
                    { new Guid("75c5a356-2021-4134-9c21-188473f24df9"), "22000-22999", 22999, 22000 },
                    { new Guid("76ec2f20-67da-49ae-9864-e7d70ae995a7"), "46000-46999", 46999, 46000 },
                    { new Guid("774ba465-f65d-458d-9889-d2930968b327"), "82000-82999", 82999, 82000 },
                    { new Guid("7d257e10-6b80-45f2-bddc-7e5e0e4396df"), "00000-00999", 10999, 0 },
                    { new Guid("7dac0c69-7bea-40aa-a005-aacb9a2cc9f1"), "92000-92999", 92999, 92000 },
                    { new Guid("84124be2-d77c-4f2d-b462-16e2f7cc6d4c"), "64000-64999", 64999, 64000 },
                    { new Guid("86540097-8536-4b4c-9224-dd514981407e"), "56000-56999", 56999, 56000 },
                    { new Guid("8ea3df2f-42c6-4180-ade4-c193b105db79"), "96000-96999", 96999, 96000 },
                    { new Guid("9551c650-c8cf-4a73-aaea-8950a5a46845"), "90000-90999", 90999, 90000 },
                    { new Guid("95742f77-dca0-4e9f-a539-edc48913ff16"), "43000-43999", 43999, 43000 },
                    { new Guid("981bce8e-32d3-4536-bace-2adc284b5d60"), "48000-48999", 48999, 48000 },
                    { new Guid("98372340-9a3f-4489-8bd4-c011303a2f02"), "13000-13999", 13999, 13000 },
                    { new Guid("987654fd-ac22-4b08-ad9c-3db3d240b1e7"), "67000-67999", 67999, 67000 },
                    { new Guid("9ae8893d-ec40-4f66-9fa9-e92b17b75ffa"), "86000-86999", 86999, 86000 },
                    { new Guid("9ee8d872-d5c0-4c94-924a-3466a5d42000"), "54000-54999", 54999, 54000 },
                    { new Guid("a28e6957-aef6-4fd2-99fb-8968393b5b79"), "58000-58999", 58999, 58000 },
                    { new Guid("a474f572-5a9b-4899-8259-6ac99bc4d7c3"), "44000-44999", 44999, 44000 },
                    { new Guid("a87d0d37-78cd-4d11-8fc3-f1fd45caaa61"), "03000-03999", 3999, 3000 },
                    { new Guid("ac8daa46-79bf-4e97-8f23-b4266433a861"), "40000-40999", 40999, 40000 },
                    { new Guid("acd7c6c9-8023-46c1-9bd3-8f8ffc2040dc"), "71000-71999", 71999, 71000 },
                    { new Guid("ad7740a0-2026-4469-832e-ddef8fa806fa"), "94000-94999", 94999, 94000 },
                    { new Guid("b1c60dc3-c086-4ee3-b687-6e1f216a1c36"), "68000-68999", 68999, 68000 },
                    { new Guid("b2bbd003-68a8-4704-9c79-94a9b755b37c"), "04000-04999", 4999, 4000 },
                    { new Guid("b3caa2a5-7e7d-475e-b11b-01ae8c428c2d"), "78000-78999", 78999, 78000 },
                    { new Guid("bd7370f6-85a5-44e7-b7d8-e3e65afc5ecd"), "47000-47999", 47999, 47000 },
                    { new Guid("bf250d65-ad92-4ef8-bea0-058df714d9da"), "52000-52999", 52999, 52000 },
                    { new Guid("bfbb2a20-5b82-4ab5-abfa-1530f00544b1"), "83000-83999", 83999, 83000 },
                    { new Guid("c1702468-73fe-424c-9823-c589c5458d39"), "69000-69999", 69999, 69000 },
                    { new Guid("c3753347-f311-4855-9f48-1fdc55d5fb77"), "50000-50999", 50999, 50000 },
                    { new Guid("c55c3a3f-2d87-4dcb-87bb-7f74527aa800"), "77000-77999", 77999, 77000 },
                    { new Guid("c61bd03d-9967-4556-a926-af0e36ec1c75"), "70000-70999", 70999, 70000 },
                    { new Guid("c78c1645-e2db-4a6b-afdc-4caf10f4b1c8"), "39000-39999", 39999, 39000 },
                    { new Guid("c78e0ea8-2092-4811-8307-5f8ef3f7dfd5"), "24000-24999", 24999, 24000 },
                    { new Guid("cc1e9bcf-3fed-45a9-b7cd-760998ce782f"), "60000-60999", 60999, 60000 },
                    { new Guid("cd916b25-e621-4e97-920d-e851c9636d54"), "34000-34999", 34999, 34000 },
                    { new Guid("d05ddc12-f7b3-4ec7-b673-566db48dbd40"), "31000-31999", 31999, 31000 },
                    { new Guid("d333a77f-bb46-41ac-886e-4d0d1d5c5c10"), "99000-99999", 99999, 99000 },
                    { new Guid("d387a03b-ba91-431b-95d1-15660cf9f519"), "29000-29999", 29999, 29000 },
                    { new Guid("d7b2781f-7b70-4517-9ceb-76c44607dc42"), "02000-02999", 2999, 2000 },
                    { new Guid("da8532c0-3ec4-449d-849f-933fd50a918e"), "84000-84999", 84999, 84000 },
                    { new Guid("dc2d6c77-1a4b-4119-a1ea-071effaae336"), "01000-01999", 1999, 1000 },
                    { new Guid("dcab36eb-2d06-4916-bcad-2eb990d3b842"), "80000-80999", 80999, 80000 },
                    { new Guid("e3154efd-cef6-4c98-84de-95cf8f00af75"), "12000-12999", 12999, 12000 },
                    { new Guid("ee249e50-ce85-4f2e-931a-b839a52129e4"), "17000-17999", 17999, 17000 },
                    { new Guid("f1975415-53fb-4d62-b356-bfab5fcb2ff3"), "76000-76999", 76999, 76000 },
                    { new Guid("f4e2ceaf-a05e-4690-838d-44e76aba660c"), "63000-63999", 63999, 63000 },
                    { new Guid("f603d426-868a-4572-9c91-eebc0e50cc9a"), "20000-20999", 20999, 20000 },
                    { new Guid("f71c3cc5-919b-4c02-84b4-db00bdf9f523"), "91000-91999", 91999, 91000 },
                    { new Guid("f9ef9b77-9dee-464d-a416-3b7b5f7de493"), "26000-26999", 26999, 26000 },
                    { new Guid("fa461914-625d-4aea-a524-03670ce8100e"), "19000-19999", 19999, 19000 },
                    { new Guid("fd0099c5-8e29-4dec-b9b1-df8cb6119d96"), "57000-57999", 57999, 57000 },
                    { new Guid("fdad5df5-4d5c-49fe-95dd-06949c5c3ca4"), "88000-88999", 88999, 88000 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("913da453-43f1-4104-aa34-273b307e30cf"), new Guid("6640169f-76e6-48d0-ad8d-073790010099"), new Guid("e3154efd-cef6-4c98-84de-95cf8f00af75") },
                    { new Guid("bef5abc4-b625-4dc6-a842-a9bd8947a505"), new Guid("9671d03d-b0d4-47e2-8f44-a3f18314e1d6"), new Guid("2c2bfc13-e2a4-4482-ad8f-41d1e573ebd6") },
                    { new Guid("c5a413ce-f8e7-4260-993c-0b4154171fab"), new Guid("879ee963-918d-4d98-a6ed-ca3c076cfaae"), new Guid("15e20133-d8db-436e-8183-4e0403e34910") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, 1 },
                    { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, 0 },
                    { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, 0 },
                    { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, 0 },
                    { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, 0 },
                    { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, 0 },
                    { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, 0 },
                    { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, 0 },
                    { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, 0 },
                    { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, 0 },
                    { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, 0 },
                    { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, 1 },
                    { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, 0 },
                    { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, 0 },
                    { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, 0 },
                    { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, 0 },
                    { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, 0 },
                    { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, 0 },
                    { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, 0 },
                    { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, 0 },
                    { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, 0 },
                    { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, 0 },
                    { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, 1 },
                    { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, 0 },
                    { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, 0 },
                    { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, 0 },
                    { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, 0 },
                    { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, 0 },
                    { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, 0 },
                    { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, 0 },
                    { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, 0 },
                    { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, 0 },
                    { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, 0 },
                    { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, 1 },
                    { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, 0 },
                    { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, 0 },
                    { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, 0 },
                    { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, 0 },
                    { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, 0 },
                    { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, 0 },
                    { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, 0 },
                    { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, 0 },
                    { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, 0 },
                    { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, 0 },
                    { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, 1 },
                    { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, 0 },
                    { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, 0 },
                    { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, 0 },
                    { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, 0 },
                    { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, 0 },
                    { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, 0 },
                    { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, 0 },
                    { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, 0 },
                    { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, 0 },
                    { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, 0 },
                    { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, 1 },
                    { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, 0 },
                    { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, 0 },
                    { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, 0 },
                    { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, 0 },
                    { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, 0 },
                    { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, 0 },
                    { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, 0 },
                    { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, 0 },
                    { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, 0 },
                    { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, 0 },
                    { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, 1 },
                    { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, 0 },
                    { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, 0 },
                    { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, 0 },
                    { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, 0 },
                    { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, 0 },
                    { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, 0 },
                    { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, 0 },
                    { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, 0 },
                    { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, 0 },
                    { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, 0 },
                    { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, 1 },
                    { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, 0 },
                    { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, 0 },
                    { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, 0 },
                    { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, 0 },
                    { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, 0 },
                    { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, 0 },
                    { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, 0 },
                    { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, 0 },
                    { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, 0 },
                    { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, 0 },
                    { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, 1 },
                    { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, 0 },
                    { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, 0 },
                    { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, 0 },
                    { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, 0 },
                    { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, 0 },
                    { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, 0 },
                    { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, 0 },
                    { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, 0 },
                    { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, 0 },
                    { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, 0 },
                    { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("11b1a8be-219d-4285-90a2-f86dff75c070"), 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, "1" },
                    { new Guid("2627255d-d371-4a3b-ace6-854130561459"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, "1" },
                    { new Guid("2cc5f7cd-c781-4e96-8dad-e1479bbc062c"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, "1" },
                    { new Guid("2fc7fdb4-9fea-4e09-abd1-0ebeaa0b8f4e"), 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, "1" },
                    { new Guid("4a8948d6-bea3-4b18-93e8-e3551f9a8e54"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, "1" },
                    { new Guid("5f31764c-03cf-4c74-8c14-d94e928cb11f"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, "1" },
                    { new Guid("635872e6-eb36-40db-a51a-e8ae54cc9dba"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0, "1" },
                    { new Guid("7a37b7ee-9d63-4d90-90a1-cdfacdc70b4c"), 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9, "1" },
                    { new Guid("7ed614e6-6a7e-41be-a7e6-610c676bd6f1"), 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, "1" },
                    { new Guid("99d33106-87ff-4bc2-ab58-95d691278981"), 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, "1" },
                    { new Guid("a45e4e3a-9b07-43e7-9180-b0d995ffbdbb"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2, "1" },
                    { new Guid("a80521ce-7cfb-4417-94e0-ec3e8db4a989"), 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, "1" },
                    { new Guid("ab77a2e7-b0e2-43fd-af1a-b6d6830dd34e"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, "1" },
                    { new Guid("ad8b0e9c-6826-4291-b95f-ed4f3835eac2"), 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3, "1" },
                    { new Guid("b621f1e9-d3ff-4d79-9758-2f6d20611a24"), 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7, "1" },
                    { new Guid("c20f54f6-c51c-4e77-abc3-8d72f8af31e9"), 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1, "1" },
                    { new Guid("c441cf19-7c98-4ac1-b457-cf0db4f4285e"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6, "1" },
                    { new Guid("d17e4792-dcf5-4b86-bdd6-5721e8452d65"), 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5, "1" },
                    { new Guid("e8e22f96-32fa-48b6-9bc9-0c22c9ad636c"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8, "1" },
                    { new Guid("fdac57d6-b18d-4c67-839a-edd0a0509e2f"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "DifficultyId", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("59cfdfa6-089e-4ec4-bd03-0708d15856f1"), 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), false, 0, 10, new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("00c585c1-5014-4e9e-a5d1-eeb9e929db18"), new Guid("bef5abc4-b625-4dc6-a842-a9bd8947a505"), new DateTime(2026, 4, 30, 16, 48, 40, 652, DateTimeKind.Local).AddTicks(8305), new DateTime(2026, 5, 14, 16, 48, 40, 652, DateTimeKind.Local).AddTicks(8319), 10, 70m, new DateTime(2026, 4, 30, 16, 48, 40, 652, DateTimeKind.Local).AddTicks(8317), 0, new Guid("7b7363ef-93ea-4609-a641-72df5a37bc25") },
                    { new Guid("27f246b4-9213-40eb-b469-2d03af7110e9"), new Guid("913da453-43f1-4104-aa34-273b307e30cf"), new DateTime(2026, 4, 30, 16, 48, 40, 649, DateTimeKind.Local).AddTicks(4831), new DateTime(2026, 5, 14, 16, 48, 40, 652, DateTimeKind.Local).AddTicks(6655), 10, 0m, new DateTime(2026, 4, 30, 16, 48, 40, 652, DateTimeKind.Local).AddTicks(5959), 0, new Guid("7b7363ef-93ea-4609-a641-72df5a37bc25") },
                    { new Guid("ece427fb-62d5-4dea-addd-6e66ea95436a"), new Guid("bef5abc4-b625-4dc6-a842-a9bd8947a505"), new DateTime(2026, 4, 30, 16, 48, 40, 652, DateTimeKind.Local).AddTicks(8324), new DateTime(2026, 5, 14, 16, 48, 40, 652, DateTimeKind.Local).AddTicks(8328), 10, 70m, new DateTime(2026, 4, 30, 16, 48, 40, 652, DateTimeKind.Local).AddTicks(8326), 0, new Guid("7b7363ef-93ea-4609-a641-72df5a37bc25") }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("3e98ca00-eaf1-4bc6-95b6-3588426175fa"), 26, new Guid("48d7cc4b-5cbc-474f-bc44-4d225c4e141c"), new Guid("913da453-43f1-4104-aa34-273b307e30cf"), new DateOnly(2000, 1, 1), 0, "alpha@test.com", null, 4, new Guid("27f246b4-9213-40eb-b469-2d03af7110e9"), "Alpha", 90210, new Guid("e3154efd-cef6-4c98-84de-95cf8f00af75"), "YxhVOJnarilBcYwCUIru6TivGhw=" },
                    { new Guid("c25e111a-b972-4c74-b118-f5f79744bff6"), 15, new Guid("879ee963-918d-4d98-a6ed-ca3c076cfaae"), new Guid("913da453-43f1-4104-aa34-273b307e30cf"), new DateOnly(2010, 5, 1), 0, "bravo@test.com", null, 1, new Guid("27f246b4-9213-40eb-b469-2d03af7110e9"), "Bravo", 15000, new Guid("2c2bfc13-e2a4-4482-ad8f-41d1e573ebd6"), "hashed" },
                    { new Guid("c60fdbdf-a16d-4431-a366-26ea2f1382d6"), 40, new Guid("49eb029c-75d9-435b-9550-8c5872386579"), new Guid("913da453-43f1-4104-aa34-273b307e30cf"), new DateOnly(1985, 10, 1), 0, "charlie@test.com", null, 2, new Guid("27f246b4-9213-40eb-b469-2d03af7110e9"), "Charlie", 10001, new Guid("15e20133-d8db-436e-8183-4e0403e34910"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("a8d06bc0-4994-4f90-a033-98fc552c09a1"), 5m, 3, new Guid("27f246b4-9213-40eb-b469-2d03af7110e9") },
                    { new Guid("e54a16e7-1ab3-48ad-a4d5-75ed4b4d8e68"), 10m, 2, new Guid("27f246b4-9213-40eb-b469-2d03af7110e9") },
                    { new Guid("f3d22222-f90f-468a-ac59-0850fe04c13e"), 45m, 1, new Guid("27f246b4-9213-40eb-b469-2d03af7110e9") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "CurrentScore", "DifficultyId", "FilledCells", "IsActive", "MarkedCells", "Mistakes", "PlayerId", "PuzzleId" },
                values: new object[] { new Guid("ddfc103c-564c-4a09-a91d-81233f0cf78a"), 0, 1, "", true, "", 0, new Guid("3e98ca00-eaf1-4bc6-95b6-3588426175fa"), new Guid("59cfdfa6-089e-4ec4-bd03-0708d15856f1") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("77574930-4b1e-456d-b68a-43d9ad59e14d"), true, new DateTime(2026, 4, 30, 21, 48, 40, 754, DateTimeKind.Utc).AddTicks(7267), null, null, new Guid("3e98ca00-eaf1-4bc6-95b6-3588426175fa"), new DateTime(2026, 3, 30, 16, 48, 40, 754, DateTimeKind.Local).AddTicks(8613), new Guid("74c90c7f-3167-44e5-b5dc-a2ba8c5c8291") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("2484ab8a-8a08-42e7-ba4c-ca9ddd8fffb2"), false, new DateTime(2026, 4, 30, 16, 48, 40, 768, DateTimeKind.Local).AddTicks(4436), new Guid("3e98ca00-eaf1-4bc6-95b6-3588426175fa"), new Guid("59cfdfa6-089e-4ec4-bd03-0708d15856f1"), new DateTime(2026, 4, 30, 16, 43, 40, 768, DateTimeKind.Local).AddTicks(3764) });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("462a5eab-2593-46b4-a23f-51fca202bf1f"), 100.0, new DateTime(2026, 4, 30, 16, 48, 40, 751, DateTimeKind.Local).AddTicks(3255), 500.0, 20.0, new Guid("3e98ca00-eaf1-4bc6-95b6-3588426175fa") },
                    { new Guid("f267332c-fa65-4350-b032-67ec516fcb5a"), 50.0, new DateTime(2026, 4, 30, 16, 48, 40, 751, DateTimeKind.Local).AddTicks(4097), 200.0, 10.0, new Guid("c25e111a-b972-4c74-b118-f5f79744bff6") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("15897665-13ec-48c4-870a-64556019f047"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1a8497bc-e48f-459e-b12f-ec4d42d8585e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("301294bc-aff4-4798-a3a2-d0088d478b42"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("39125eee-92b3-4cfe-9f27-039070414e05"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("411abc9f-ba4d-4ee1-b65b-89b37394d70c"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("487ad901-17f7-44ad-a7db-a1c73e5d33fc"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("50548269-c0e0-401b-b89a-83cb057ee60f"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("52b82d1c-8693-4bc5-8bd2-06db4a518ad6"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("787846bd-3930-4421-a6cd-51bc6922c6aa"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("871e03cf-1afd-4cd2-a161-01df4905e0b4"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9278508b-5baf-4ffc-a800-d68d8b632d9a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("972239f3-47ad-4352-9775-87c9c09827e1"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b3c09d40-0eed-43dd-8cd4-84073c694dcf"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bdcc34a3-2f1c-46f4-a986-b56bb8771463"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c36fb907-64cc-44e0-8361-761adc67b90f"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("cf2d3bc3-6f3f-45b3-b63b-103c4b356d67"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("cf8fad8a-54b8-4ab3-b3f1-074d5fc509fb"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d817d8f0-ad67-43bb-aa93-4adae6dadc95"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e2cacd42-ea74-4bda-a602-311e45139b99"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("eefc34d6-c7fa-4f5d-abcf-3e49f4d96acc"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c5a413ce-f8e7-4260-993c-0b4154171fab"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("11b1a8be-219d-4285-90a2-f86dff75c070"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2627255d-d371-4a3b-ace6-854130561459"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2cc5f7cd-c781-4e96-8dad-e1479bbc062c"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2fc7fdb4-9fea-4e09-abd1-0ebeaa0b8f4e"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("4a8948d6-bea3-4b18-93e8-e3551f9a8e54"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5f31764c-03cf-4c74-8c14-d94e928cb11f"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("635872e6-eb36-40db-a51a-e8ae54cc9dba"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("7a37b7ee-9d63-4d90-90a1-cdfacdc70b4c"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("7ed614e6-6a7e-41be-a7e6-610c676bd6f1"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("99d33106-87ff-4bc2-ab58-95d691278981"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("a45e4e3a-9b07-43e7-9180-b0d995ffbdbb"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("a80521ce-7cfb-4417-94e0-ec3e8db4a989"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("ab77a2e7-b0e2-43fd-af1a-b6d6830dd34e"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("ad8b0e9c-6826-4291-b95f-ed4f3835eac2"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("b621f1e9-d3ff-4d79-9758-2f6d20611a24"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("c20f54f6-c51c-4e77-abc3-8d72f8af31e9"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("c441cf19-7c98-4ac1-b457-cf0db4f4285e"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d17e4792-dcf5-4b86-bdd6-5721e8452d65"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e8e22f96-32fa-48b6-9bc9-0c22c9ad636c"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("fdac57d6-b18d-4c67-839a-edd0a0509e2f"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("17bf05da-7ead-4988-a13a-810ba42426b4"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("5a0c21e5-604f-40ee-8378-90066f91540d"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("c60fdbdf-a16d-4431-a366-26ea2f1382d6"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("a8d06bc0-4994-4f90-a033-98fc552c09a1"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("e54a16e7-1ab3-48ad-a4d5-75ed4b4d8e68"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("f3d22222-f90f-468a-ac59-0850fe04c13e"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("ddfc103c-564c-4a09-a91d-81233f0cf78a"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("933328d8-70d5-41c9-8615-eefdf1881ba3"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("a065d616-65dd-43d1-9330-b0513a421f11"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("a14cd32f-93ed-45f4-b8c7-060658de5d15"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("c5b3e207-7c59-404d-9dbd-2fe2d4b20814"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("77574930-4b1e-456d-b68a-43d9ad59e14d"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("2484ab8a-8a08-42e7-ba4c-ca9ddd8fffb2"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("8fb5f7d6-e92b-43bc-8df7-1a4e15640d5a"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("b0b83704-28a3-4c02-81d3-beeb53fb4e69"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("cd186d52-fc4c-48f8-89a6-96b652f68448"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("00c585c1-5014-4e9e-a5d1-eeb9e929db18"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("ece427fb-62d5-4dea-addd-6e66ea95436a"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("462a5eab-2593-46b4-a23f-51fca202bf1f"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("f267332c-fa65-4350-b032-67ec516fcb5a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0288cd1a-6550-4f63-8775-53c449392609"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("089491dc-de52-4f20-be17-a5d1062ed3b9"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("09f4041f-6de0-4f66-8ff8-39f46b6da437"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0a3aeb49-3dbf-4ae0-a1c2-5c67e54e2af0"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0bb1fff6-c85c-4408-99ed-9f0e12ab989a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0d0016d7-b0ad-481a-8ea0-399503f80782"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("107499c1-f81a-4de5-af9c-79c91c9aa54c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("12cec77f-c8b5-42df-bb50-7102e1a32ea2"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1311e3e9-8b2b-4ad5-b0d9-83e2dcccf593"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1405177e-e575-4359-981f-4212a38a1368"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("142f7147-d60c-4ea4-8e20-f222ebf35d2d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1634d866-a0bf-4b32-a38a-c2378856d09c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1a827e32-8465-4748-8c59-0fec2c1b1716"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1b2f9434-f76e-476e-9cc5-877661a01d66"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1b4826d1-41cf-44d7-9feb-bce6ef19e43e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1b60ea2b-e4dd-4ebb-a946-8bfd54de46c1"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1ea5c77f-3207-4298-a571-384f5c2cfb4f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("21f3928f-b168-47e9-870a-0a5db7cf6ea8"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("22c29dfe-dcaa-4ae3-a430-189562bed2b0"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2b488c42-f1b4-4a32-b7bd-ecc498513606"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3bb62faf-c4d0-42aa-ac44-38beb0f748ec"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3bd04668-31a1-4021-9b68-cc0cccb3acb1"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3f8e5e1c-2a2a-4069-ad0b-f84f4900d03a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("41e2f385-45a2-4fd2-a665-7a7ef8f48864"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("41f422fc-1562-4382-8eaf-49cc3cce7f96"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("42b7aad5-a01e-408f-8c34-0225e3cac497"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("46b3ef97-0757-4506-9215-846882c6b666"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4a3336ea-3a80-45f9-b151-84612fd7033c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("50be1666-3304-4eaf-9ed7-cfb2e67c48c7"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5185c1ee-2096-4cf7-b9b0-24d512f12056"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("51fb5c88-c9e8-44bd-a33c-f0a9b02f2a0a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("55dd6373-81f7-476f-8018-6de1223265d3"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5a3470d2-818d-48ac-8a50-a84c7a34fc83"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5bd9a458-13bd-4e7a-9d23-9be5132e49dc"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5d94bc5e-9293-4cbc-a918-e5194405823b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5ebcc200-42ca-4d3f-91ca-42c337b489f1"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6012b840-ac44-4c9a-92f7-6d4cf53b8ad1"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("609e7af6-c180-46fd-8e26-2057245fb85e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("60b21656-b6c3-4774-b7d6-1abb66ec64ed"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("61e81dfa-dec5-4594-9965-077ed2f7c1b4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("66433fe1-035b-4998-945d-63e3cbd7b283"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6aaec371-fc65-42e3-a65e-05b96fd01f5c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6cf4dc1e-f85a-43d0-b9a1-a43194f0621b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6e2c1e7a-62a0-4275-b93c-90892b5280a7"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("730a07dc-6d00-489e-9614-8f9caa9cc1ba"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("755461c5-40f3-459a-b685-2b582d654bab"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("75c5a356-2021-4134-9c21-188473f24df9"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("76ec2f20-67da-49ae-9864-e7d70ae995a7"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("774ba465-f65d-458d-9889-d2930968b327"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7d257e10-6b80-45f2-bddc-7e5e0e4396df"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7dac0c69-7bea-40aa-a005-aacb9a2cc9f1"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("84124be2-d77c-4f2d-b462-16e2f7cc6d4c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("86540097-8536-4b4c-9224-dd514981407e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8ea3df2f-42c6-4180-ade4-c193b105db79"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9551c650-c8cf-4a73-aaea-8950a5a46845"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("95742f77-dca0-4e9f-a539-edc48913ff16"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("981bce8e-32d3-4536-bace-2adc284b5d60"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("98372340-9a3f-4489-8bd4-c011303a2f02"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("987654fd-ac22-4b08-ad9c-3db3d240b1e7"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9ae8893d-ec40-4f66-9fa9-e92b17b75ffa"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9ee8d872-d5c0-4c94-924a-3466a5d42000"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a28e6957-aef6-4fd2-99fb-8968393b5b79"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a474f572-5a9b-4899-8259-6ac99bc4d7c3"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a87d0d37-78cd-4d11-8fc3-f1fd45caaa61"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ac8daa46-79bf-4e97-8f23-b4266433a861"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("acd7c6c9-8023-46c1-9bd3-8f8ffc2040dc"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ad7740a0-2026-4469-832e-ddef8fa806fa"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b1c60dc3-c086-4ee3-b687-6e1f216a1c36"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b2bbd003-68a8-4704-9c79-94a9b755b37c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b3caa2a5-7e7d-475e-b11b-01ae8c428c2d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bd7370f6-85a5-44e7-b7d8-e3e65afc5ecd"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bf250d65-ad92-4ef8-bea0-058df714d9da"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bfbb2a20-5b82-4ab5-abfa-1530f00544b1"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c1702468-73fe-424c-9823-c589c5458d39"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c3753347-f311-4855-9f48-1fdc55d5fb77"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c55c3a3f-2d87-4dcb-87bb-7f74527aa800"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c61bd03d-9967-4556-a926-af0e36ec1c75"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c78c1645-e2db-4a6b-afdc-4caf10f4b1c8"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c78e0ea8-2092-4811-8307-5f8ef3f7dfd5"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("cc1e9bcf-3fed-45a9-b7cd-760998ce782f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("cd916b25-e621-4e97-920d-e851c9636d54"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d05ddc12-f7b3-4ec7-b673-566db48dbd40"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d333a77f-bb46-41ac-886e-4d0d1d5c5c10"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d387a03b-ba91-431b-95d1-15660cf9f519"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d7b2781f-7b70-4517-9ceb-76c44607dc42"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("da8532c0-3ec4-449d-849f-933fd50a918e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("dc2d6c77-1a4b-4119-a1ea-071effaae336"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("dcab36eb-2d06-4916-bcad-2eb990d3b842"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ee249e50-ce85-4f2e-931a-b839a52129e4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f1975415-53fb-4d62-b356-bfab5fcb2ff3"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f4e2ceaf-a05e-4690-838d-44e76aba660c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f603d426-868a-4572-9c91-eebc0e50cc9a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f71c3cc5-919b-4c02-84b4-db00bdf9f523"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f9ef9b77-9dee-464d-a416-3b7b5f7de493"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("fa461914-625d-4aea-a524-03670ce8100e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("fd0099c5-8e29-4dec-b9b1-df8cb6119d96"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("fdad5df5-4d5c-49fe-95dd-06949c5c3ca4"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("49eb029c-75d9-435b-9550-8c5872386579"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bef5abc4-b625-4dc6-a842-a9bd8947a505"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("3e98ca00-eaf1-4bc6-95b6-3588426175fa"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("c25e111a-b972-4c74-b118-f5f79744bff6"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("59cfdfa6-089e-4ec4-bd03-0708d15856f1"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("74c90c7f-3167-44e5-b5dc-a2ba8c5c8291"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("15e20133-d8db-436e-8183-4e0403e34910"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("48d7cc4b-5cbc-474f-bc44-4d225c4e141c"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("879ee963-918d-4d98-a6ed-ca3c076cfaae"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9671d03d-b0d4-47e2-8f44-a3f18314e1d6"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("3d3f08f7-229a-40ec-ae59-297765f03ec2"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("27f246b4-9213-40eb-b469-2d03af7110e9"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2c2bfc13-e2a4-4482-ad8f-41d1e573ebd6"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("913da453-43f1-4104-aa34-273b307e30cf"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("7b7363ef-93ea-4609-a641-72df5a37bc25"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6640169f-76e6-48d0-ad8d-073790010099"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e3154efd-cef6-4c98-84de-95cf8f00af75"));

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
        }
    }
}
