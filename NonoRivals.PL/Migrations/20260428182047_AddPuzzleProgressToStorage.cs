using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class AddPuzzleProgressToStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("11b6d01a-a37b-44b0-907f-f8cc561e1c45"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("24f988a3-4b28-45a0-a8ac-c500360f736c"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3630d27b-e0ef-40a7-92f8-429707f0d18a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4e277d22-082c-489f-9221-fdccee4c8274"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("58323a1b-5571-422b-9e59-65e3a77c17f8"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5d65bb87-5f06-4747-802d-4b6d23658bd4"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("686d2e07-079f-429f-bd53-a793894a116a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6b67d0cd-b0e3-41d0-a889-5f6db1c61b50"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7373d446-cf1e-43f1-bc33-ccd173bf6dd4"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("75be1b53-dce7-41a8-88aa-5fd2ded7d931"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7a137e80-8516-40e1-b833-9371e2424001"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8506e703-f719-4de7-9e44-da9e64ab81be"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9f3e2c8d-0ac0-44b9-9424-76ab94da3a01"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("aba8ad5d-5868-42d7-923d-0aa902d7b25b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b3c58de3-68e2-406b-98c5-8d479debfe00"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("cb85d3b7-0323-4dd8-ad6c-d5ecc9b97f2d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d4581a42-8369-4d88-8af0-010c53fd9c3b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e6aa1fa6-5fb5-4f5f-87b1-09160834f41f"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("eb236947-a17f-43c6-9348-5767cb8c89a1"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f9d80a3d-6f9e-4462-9426-a1bc41c29599"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("345b976d-1b9f-4431-bb8a-3fb6c95f506b"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("1c8347da-748f-4451-b309-aeca0c53a6b1"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("34a04705-66a6-486a-8f29-a9a0aff81f65"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("3c048ad4-f2c5-4093-891b-409cfd0cac12"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("3e334500-531c-4b75-b311-b805c5378996"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5e53f826-c188-47cc-8533-1775161faab0"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("625e647c-e8ec-4819-9085-fc8d288ed900"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("7a8ff1bd-b5fa-4a65-a198-3e45b5619815"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8063e715-7dea-468b-8e7b-287ca79be4ee"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("899c4c11-1507-447b-b6f1-a839073318d0"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8b62160c-559a-4e56-890e-10b140a703d6"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8e23f0a5-a947-4aeb-88c7-3e427f16902a"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("bddebfd8-7964-4350-bed4-5cd6541853e4"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("be92db69-e502-40f0-ab4e-7038ce4ad4bf"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("c5d0ac08-80f3-4e12-9699-e30bc29dd377"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d0ddd290-7014-479b-9339-2989f922a5eb"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d88feffd-73a3-45cd-b9b4-0019459908f8"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("ddd6ef85-d889-4347-937c-ffd784d45ce3"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("ded7e84f-9428-4913-b262-ff99aa94c6a3"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e62f8461-06ce-4b47-93c3-84916f11d1d7"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("fc529303-8cc8-43cd-8434-767b7c73e0a0"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("28e0b9d0-65ea-4884-8034-3edd5b3dd649"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("8276aad8-e9f0-4d09-b441-43c5382df020"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("778c0523-5e06-4076-a5b2-6c4079d167c8"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("2b0a4e4b-8ab3-4997-b276-1331b40375c0"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("670ee1af-bb10-4fe7-bb97-0b54254b9a79"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("e6bf882e-2a89-49b9-b23b-36dcaead0657"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("600e53fe-eccf-4ea1-ab72-4b11b2eeec77"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("4013e762-a7b0-444e-a878-cd6d78f8ed1d"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("c93f4698-d0b6-4b3b-9142-cd1d6b8b343c"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("cd6492e9-5187-4f35-a306-d94a7d5eab6b"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("d5b1333b-83cd-4f24-9a8e-bf76c82219cd"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("92bb40fa-8416-43d9-baef-9f83dd8f2990"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("108c5772-45f2-440b-87f3-123b0f0a3908"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("0624692f-4ec0-4b73-b1a7-58aad2d5048a"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("61a473cf-4f2d-4036-8c20-238d4435e502"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("fd40ff30-4e50-4c62-a3db-afd59394b75f"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("c2229a46-efe5-4d7c-b714-bdb4adae49f2"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("cd2834c5-9495-4e4e-b22e-1adc8117cf74"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("4b6228be-4394-48d9-b8d8-0a1fe555d414"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("533dcb23-c288-4804-ac40-4b28b94a16b6"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("00cf8ecd-ede9-4cbe-a72b-008b5ed53f1e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0541c00b-acab-445e-9912-53d045b3b1f6"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1d89da19-8bba-47e6-b04a-531ea77d4507"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1ea4a086-5237-4dbc-b1d8-8e28ec6c1c03"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4fc5b764-8ba3-4a56-bf67-aa22faeebc91"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("76322627-7d38-40fa-b3b7-3a0ce8ee17bb"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("90b26b2b-2fbf-4058-bd6f-167cdbd14cb5"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b1023184-b005-4231-9853-62352d0ba073"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c83f933d-4d8a-494b-a162-3c1ad2c15708"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("42006b7b-a0ad-46b8-9344-8978c6eca63b"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("11fdd76a-0a3d-4aa2-a829-7150f40a283d"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("45f31085-0767-40c4-a02e-58e8818059a4"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("fe281d94-1da4-4ef4-9d71-ff1c4e1c56ae"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("e91c78a9-290d-4143-aa66-f47ad66e6f4e"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("7c7024de-316b-4558-8abf-092899a427db"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("86ce624f-e1a7-4260-b000-1013ee0163b1"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("45c783f5-61cf-49d4-af83-1b1ab855e1fe"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("56e01c76-3a3c-4db4-b655-eee142ee999d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6f677c45-d63c-4e57-89e7-22291d65686c"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("23468745-7a92-40da-a909-ac1a5deff029"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("000673c0-8304-482c-a359-d41ec0b9ab37"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("6a3d05f5-071c-4152-82e5-4aa5d236275c"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("505899d0-a8b9-40a0-ae2a-f6038a43d1f8"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8e315140-79c2-439a-a87c-e21392e1cd4f"));

            migrationBuilder.AddColumn<int>(
                name: "CurrentScore",
                table: "tblPuzzleStorages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "FilledCells",
                table: "tblPuzzleStorages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MarkedCells",
                table: "tblPuzzleStorages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Mistakes",
                table: "tblPuzzleStorages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("0df46954-b715-438d-80cf-c582778cd69d"), 76, 73, "73-76" },
                    { new Guid("0edc6672-ab27-42eb-a28c-4ada6816cbd4"), 88, 85, "85-88" },
                    { new Guid("1929a7ca-fe17-4e1e-96c8-339dc8d7ddc0"), 28, 25, "25-28" },
                    { new Guid("1dcb7796-6b98-4d18-b911-36a95c84e4ed"), 52, 49, "49-52" },
                    { new Guid("4072b11b-992c-49f0-9331-aa82ee8ba08f"), 56, 53, "53-56" },
                    { new Guid("45081d2d-ed26-4a2b-bfd7-863b02234ef2"), 68, 65, "65-68" },
                    { new Guid("549d0101-40df-4961-b605-d82e44e3b27a"), 72, 69, "69-72" },
                    { new Guid("7419192c-671c-4b92-b45d-beb11ef4de89"), 20, 17, "17-20" },
                    { new Guid("755b13ee-cc59-4005-8bcc-b1722d6a4f1d"), 36, 33, "33-36" },
                    { new Guid("772073dd-5fbe-48f4-89d9-36662e2077ed"), 12, 9, "9-12" },
                    { new Guid("86fa2092-7844-4c03-8bb3-86aadc6c3829"), 84, 81, "81-84" },
                    { new Guid("8f566f1c-757a-404c-8892-d5bb564a7f65"), 16, 13, "13-16" },
                    { new Guid("9fd73ff3-599e-4427-85b3-6065a772e9c6"), 92, 89, "89-92" },
                    { new Guid("ac0cef49-badd-49d3-a2dc-157ea16e9d2b"), 96, 93, "93-96" },
                    { new Guid("b1b3e5eb-86ef-498b-a6d2-71acec4cedc8"), 32, 29, "29-32" },
                    { new Guid("bac9dc0c-6e60-422f-b45d-a920a66b56c0"), 4, 0, "0-4" },
                    { new Guid("c4b5eb50-c0cf-4710-ad1f-b7c4d809c918"), 64, 61, "61-64" },
                    { new Guid("c5895800-abe7-4c9a-88e6-48eaab621f2f"), 80, 77, "77-80" },
                    { new Guid("c856cc9e-cb55-4e78-b628-186f870b7ea0"), 60, 57, "57-60" },
                    { new Guid("ddce1f26-7a43-49ea-b5f2-2cd3bb1f81e9"), 44, 41, "41-44" },
                    { new Guid("e1e369a0-837a-4b00-867c-1c92ad48ab6d"), 24, 21, "21-24" },
                    { new Guid("ea24e1ab-da76-42ab-91f1-13655e561aa1"), 40, 37, "37-40" },
                    { new Guid("ecb35c68-ed29-4643-9f7e-928204597d51"), 8, 5, "5-8" },
                    { new Guid("f26a4f3b-92e5-4a80-b268-319d02cef1a7"), 100, 97, "97-100" },
                    { new Guid("f9e0d7ba-5a90-4060-8fe6-c03f6b415bbd"), 48, 45, "45-48" }
                });

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 1,
                column: "Id",
                value: new Guid("7bb67470-d5a1-40a2-9cb3-f33eb06950be"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 2,
                column: "Id",
                value: new Guid("a241d6f2-2d68-4c8e-b953-4f91f2b62f29"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 3,
                column: "Id",
                value: new Guid("5d4eef15-d4aa-4f42-b788-41edc0c98956"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 4,
                column: "Id",
                value: new Guid("e729e624-d258-4f19-b63e-5d548f973edf"));

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("677155d2-ccf2-4571-8e03-7dc91e1a68c1"), 2 },
                    { new Guid("73e84c15-17df-44b9-8a71-cf194cbaa076"), 3 },
                    { new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("1de58011-3d57-4af3-805d-b2303f760439"), "Inactive" },
                    { new Guid("4af643d6-2ab0-489b-90ec-4c082c85d210"), "HoldingForTournament" },
                    { new Guid("51f0466c-216a-42ca-abae-29413b24eff0"), "Suspended" },
                    { new Guid("b10b78c3-aba5-4fe0-b0e5-ab580e064264"), "Cancelled" },
                    { new Guid("c0a24929-6fdd-4e61-9204-783afa9ab13e"), "Active" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("428aafac-0a63-4e41-92f3-9abd88700e97"), "Open" },
                    { new Guid("cf03332a-c0dd-47b8-a536-3aa652002844"), "Completed" },
                    { new Guid("d43f6a8b-9bbc-44ff-830e-8cb2674df1fd"), "Active" },
                    { new Guid("ecdd700e-132c-45ba-9211-9f1b997d65ed"), "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("189ab96a-cd15-4465-bc12-665f9bd085bc"), "10400-10499", 10499, 10400 },
                    { new Guid("1c683e04-2a68-40cc-aefe-741364a6b582"), "10300-10399", 10399, 10300 },
                    { new Guid("4559b6a8-c497-472e-a509-71338da8c9bc"), "10500-10599", 10599, 10500 },
                    { new Guid("52f92961-584c-4c90-9ad4-669d9e4358ff"), "10200-10299", 10299, 10200 },
                    { new Guid("5d964655-f294-4edc-ba66-cc165343fe54"), "11100-11199", 11199, 11100 },
                    { new Guid("85eff550-5fce-42b0-b6c4-55bf5b64a52d"), "10900-10999", 10999, 10900 },
                    { new Guid("939ac4c3-44e3-4161-9708-1681a1d5b7d0"), "10800-10899", 10899, 10800 },
                    { new Guid("aaa3d746-2c96-4d2d-9215-3d405ba14094"), "10100-10199", 10199, 10100 },
                    { new Guid("b71664ea-2067-40f2-a00d-8dd048fe2bbd"), "11000-11099", 11099, 11000 },
                    { new Guid("d8c090ad-9a85-4fea-b5fd-838472f7c8d2"), "10600-10699", 10699, 10600 },
                    { new Guid("e9d9a4e0-6aac-4828-822c-9b9691869e63"), "10700-10799", 10799, 10700 },
                    { new Guid("eac5d8b1-0db9-4516-bf59-40885cefd38b"), "10000-10099", 10099, 10000 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("8776b7ae-99e0-4ffc-a61e-400356fddc60"), new Guid("ecb35c68-ed29-4643-9f7e-928204597d51"), new Guid("eac5d8b1-0db9-4516-bf59-40885cefd38b") },
                    { new Guid("896bd1d0-4b98-442e-bb2f-dbc3b3b570bf"), new Guid("772073dd-5fbe-48f4-89d9-36662e2077ed"), new Guid("52f92961-584c-4c90-9ad4-669d9e4358ff") },
                    { new Guid("b7c9f283-b7be-46b1-9501-b29ded8ac143"), new Guid("8f566f1c-757a-404c-8892-d5bb564a7f65"), new Guid("aaa3d746-2c96-4d2d-9215-3d405ba14094") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, 1 },
                    { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, 0 },
                    { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, 0 },
                    { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, 0 },
                    { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, 0 },
                    { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, 0 },
                    { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, 0 },
                    { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, 0 },
                    { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, 0 },
                    { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, 0 },
                    { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, 0 },
                    { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, 1 },
                    { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, 0 },
                    { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, 0 },
                    { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, 0 },
                    { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, 0 },
                    { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, 0 },
                    { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, 0 },
                    { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, 0 },
                    { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, 0 },
                    { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, 0 },
                    { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, 0 },
                    { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, 1 },
                    { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, 0 },
                    { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, 0 },
                    { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, 0 },
                    { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, 0 },
                    { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, 0 },
                    { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, 0 },
                    { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, 0 },
                    { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, 0 },
                    { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, 0 },
                    { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, 0 },
                    { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, 1 },
                    { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, 0 },
                    { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, 0 },
                    { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, 0 },
                    { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, 0 },
                    { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, 0 },
                    { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, 0 },
                    { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, 0 },
                    { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, 0 },
                    { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, 0 },
                    { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, 0 },
                    { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, 1 },
                    { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, 0 },
                    { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, 0 },
                    { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, 0 },
                    { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, 0 },
                    { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, 0 },
                    { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, 0 },
                    { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, 0 },
                    { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, 0 },
                    { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, 0 },
                    { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, 0 },
                    { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, 1 },
                    { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, 0 },
                    { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, 0 },
                    { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, 0 },
                    { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, 0 },
                    { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, 0 },
                    { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, 0 },
                    { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, 0 },
                    { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, 0 },
                    { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, 0 },
                    { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, 0 },
                    { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, 1 },
                    { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, 0 },
                    { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, 0 },
                    { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, 0 },
                    { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, 0 },
                    { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, 0 },
                    { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, 0 },
                    { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, 0 },
                    { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, 0 },
                    { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, 0 },
                    { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, 0 },
                    { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, 1 },
                    { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, 0 },
                    { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, 0 },
                    { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, 0 },
                    { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, 0 },
                    { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, 0 },
                    { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, 0 },
                    { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, 0 },
                    { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, 0 },
                    { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, 0 },
                    { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, 0 },
                    { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, 1 },
                    { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, 0 },
                    { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, 0 },
                    { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, 0 },
                    { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, 0 },
                    { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, 0 },
                    { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, 0 },
                    { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, 0 },
                    { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, 0 },
                    { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, 0 },
                    { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, 0 },
                    { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("2261e079-acce-4f82-8964-55170fa38092"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, "1" },
                    { new Guid("24b749ee-8f70-404a-bb1c-229f761e7bb3"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, "1" },
                    { new Guid("278430fe-68cc-4c61-8cbf-d056d4aabb46"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, "1" },
                    { new Guid("28cafd7c-d472-40e1-8a81-804e7b096856"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, "1" },
                    { new Guid("2c420c33-a6a3-491e-86b1-1c10a5d3d486"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, "1" },
                    { new Guid("35a2e69a-8a82-48ad-94cc-aca09a8a0029"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, "1" },
                    { new Guid("3c2d6b3c-ceed-4415-85bc-26254d2ea2f0"), 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, "1" },
                    { new Guid("4783f1d4-589f-40e0-a95b-1a6d2eecca99"), 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0, "1" },
                    { new Guid("53103ef1-c537-44c4-a2d6-f4dcd14389c9"), 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3, "1" },
                    { new Guid("5a451cd7-55c8-4a4f-82ee-3a46960884ef"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, "1" },
                    { new Guid("5ba45fb7-b1ee-4c34-9ee9-ecc351388333"), 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, "1" },
                    { new Guid("82659287-3460-4b6a-9f2a-3f77308dffe8"), 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7, "1" },
                    { new Guid("9c35bed6-334d-4d7c-b609-5d4eb7966156"), 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4, "1" },
                    { new Guid("b40bd330-2d25-4d42-a47c-fd87806fd294"), 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9, "1" },
                    { new Guid("c7f7e60a-c7fb-48be-bceb-4844b829789f"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6, "1" },
                    { new Guid("cf0ba388-40a5-4b12-b8da-934c99a69242"), 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8, "1" },
                    { new Guid("cf23c561-fa74-4e45-863f-93648415eb7c"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, "1" },
                    { new Guid("dd0336e9-29cf-4bf4-8ada-40d8516c26d2"), 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2, "1" },
                    { new Guid("e54c4658-b109-4f78-99b5-5a3399d83d7e"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5, "1" },
                    { new Guid("fb828dd5-79af-44b0-8b32-23aefe2ad3be"), 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "DifficultyId", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("15485a28-2e19-4573-b541-dfac118c87a2"), 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), false, 0, 10, new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("c348bdc6-a27b-492e-9584-e1a201a4baf5"), new Guid("8776b7ae-99e0-4ffc-a61e-400356fddc60"), new DateTime(2026, 4, 28, 13, 20, 45, 706, DateTimeKind.Local).AddTicks(4063), new DateTime(2026, 5, 12, 13, 20, 45, 706, DateTimeKind.Local).AddTicks(4066), 10, 70m, new DateTime(2026, 4, 28, 13, 20, 45, 706, DateTimeKind.Local).AddTicks(4064), 0, new Guid("d43f6a8b-9bbc-44ff-830e-8cb2674df1fd") },
                    { new Guid("d7dc9c2c-99b8-41b9-8528-124ac94c2b2f"), new Guid("896bd1d0-4b98-442e-bb2f-dbc3b3b570bf"), new DateTime(2026, 4, 28, 13, 20, 45, 702, DateTimeKind.Local).AddTicks(8686), new DateTime(2026, 5, 12, 13, 20, 45, 706, DateTimeKind.Local).AddTicks(2681), 10, 0m, new DateTime(2026, 4, 28, 13, 20, 45, 706, DateTimeKind.Local).AddTicks(2095), 0, new Guid("d43f6a8b-9bbc-44ff-830e-8cb2674df1fd") },
                    { new Guid("e575cd90-1a36-4c60-8f90-349f1c5f21e6"), new Guid("8776b7ae-99e0-4ffc-a61e-400356fddc60"), new DateTime(2026, 4, 28, 13, 20, 45, 706, DateTimeKind.Local).AddTicks(4045), new DateTime(2026, 5, 12, 13, 20, 45, 706, DateTimeKind.Local).AddTicks(4057), 10, 70m, new DateTime(2026, 4, 28, 13, 20, 45, 706, DateTimeKind.Local).AddTicks(4055), 0, new Guid("d43f6a8b-9bbc-44ff-830e-8cb2674df1fd") }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("4fe44215-f428-45f9-9c90-02cd90709247"), 40, new Guid("e1e369a0-837a-4b00-867c-1c92ad48ab6d"), new Guid("896bd1d0-4b98-442e-bb2f-dbc3b3b570bf"), new DateOnly(1985, 10, 1), 0, "charlie@test.com", null, 2, new Guid("d7dc9c2c-99b8-41b9-8528-124ac94c2b2f"), "Charlie", 10001, new Guid("aaa3d746-2c96-4d2d-9215-3d405ba14094"), "hashed" },
                    { new Guid("6008c7ab-0a43-4f51-95dd-90d6c1ec4ac0"), 15, new Guid("8f566f1c-757a-404c-8892-d5bb564a7f65"), new Guid("896bd1d0-4b98-442e-bb2f-dbc3b3b570bf"), new DateOnly(2010, 5, 1), 0, "bravo@test.com", null, 1, new Guid("d7dc9c2c-99b8-41b9-8528-124ac94c2b2f"), "Bravo", 15000, new Guid("eac5d8b1-0db9-4516-bf59-40885cefd38b"), "hashed" },
                    { new Guid("9327ae0a-fb40-4efd-ace0-39db84cf2733"), 26, new Guid("1929a7ca-fe17-4e1e-96c8-339dc8d7ddc0"), new Guid("896bd1d0-4b98-442e-bb2f-dbc3b3b570bf"), new DateOnly(2000, 1, 1), 0, "alpha@test.com", null, 4, new Guid("d7dc9c2c-99b8-41b9-8528-124ac94c2b2f"), "Alpha", 90210, new Guid("52f92961-584c-4c90-9ad4-669d9e4358ff"), "YxhVOJnarilBcYwCUIru6TivGhw=" }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("2e38b894-7662-4a61-9aed-c41a26f3f5f8"), 5m, 3, new Guid("d7dc9c2c-99b8-41b9-8528-124ac94c2b2f") },
                    { new Guid("63da5972-4985-4743-ad7c-c346f5f45509"), 10m, 2, new Guid("d7dc9c2c-99b8-41b9-8528-124ac94c2b2f") },
                    { new Guid("a7251b2a-e744-40d3-9433-639488b9115c"), 45m, 1, new Guid("d7dc9c2c-99b8-41b9-8528-124ac94c2b2f") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "CurrentScore", "DifficultyId", "FilledCells", "IsActive", "MarkedCells", "Mistakes", "PlayerId", "PuzzleId" },
                values: new object[] { new Guid("621b0673-df6b-4379-a682-a22f9950b4bb"), 0, 1, "", true, "", 0, new Guid("9327ae0a-fb40-4efd-ace0-39db84cf2733"), new Guid("15485a28-2e19-4573-b541-dfac118c87a2") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("58fc3ce5-a520-44bc-be6e-e68a19764dff"), true, new DateTime(2026, 4, 28, 18, 20, 45, 777, DateTimeKind.Utc).AddTicks(7958), null, null, new Guid("9327ae0a-fb40-4efd-ace0-39db84cf2733"), new DateTime(2026, 3, 28, 13, 20, 45, 777, DateTimeKind.Local).AddTicks(9131), new Guid("c0a24929-6fdd-4e61-9204-783afa9ab13e") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("12efc9ae-2682-4b58-b8bb-e2b640042efb"), false, new DateTime(2026, 4, 28, 13, 20, 45, 789, DateTimeKind.Local).AddTicks(5433), new Guid("9327ae0a-fb40-4efd-ace0-39db84cf2733"), new Guid("15485a28-2e19-4573-b541-dfac118c87a2"), new DateTime(2026, 4, 28, 13, 15, 45, 789, DateTimeKind.Local).AddTicks(4398) });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("6288740e-5eb5-4cf5-8efa-2dc0633a9547"), 100.0, new DateTime(2026, 4, 28, 13, 20, 45, 775, DateTimeKind.Local).AddTicks(2953), 500.0, 20.0, new Guid("9327ae0a-fb40-4efd-ace0-39db84cf2733") },
                    { new Guid("af6e65f5-063e-48bd-85d4-66663b45c15f"), 50.0, new DateTime(2026, 4, 28, 13, 20, 45, 775, DateTimeKind.Local).AddTicks(3542), 200.0, 10.0, new Guid("6008c7ab-0a43-4f51-95dd-90d6c1ec4ac0") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0df46954-b715-438d-80cf-c582778cd69d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0edc6672-ab27-42eb-a28c-4ada6816cbd4"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1dcb7796-6b98-4d18-b911-36a95c84e4ed"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4072b11b-992c-49f0-9331-aa82ee8ba08f"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("45081d2d-ed26-4a2b-bfd7-863b02234ef2"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("549d0101-40df-4961-b605-d82e44e3b27a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7419192c-671c-4b92-b45d-beb11ef4de89"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("755b13ee-cc59-4005-8bcc-b1722d6a4f1d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("86fa2092-7844-4c03-8bb3-86aadc6c3829"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9fd73ff3-599e-4427-85b3-6065a772e9c6"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ac0cef49-badd-49d3-a2dc-157ea16e9d2b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b1b3e5eb-86ef-498b-a6d2-71acec4cedc8"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bac9dc0c-6e60-422f-b45d-a920a66b56c0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c4b5eb50-c0cf-4710-ad1f-b7c4d809c918"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c5895800-abe7-4c9a-88e6-48eaab621f2f"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c856cc9e-cb55-4e78-b628-186f870b7ea0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ddce1f26-7a43-49ea-b5f2-2cd3bb1f81e9"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ea24e1ab-da76-42ab-91f1-13655e561aa1"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f26a4f3b-92e5-4a80-b268-319d02cef1a7"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f9e0d7ba-5a90-4060-8fe6-c03f6b415bbd"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b7c9f283-b7be-46b1-9501-b29ded8ac143"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2261e079-acce-4f82-8964-55170fa38092"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("24b749ee-8f70-404a-bb1c-229f761e7bb3"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("278430fe-68cc-4c61-8cbf-d056d4aabb46"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("28cafd7c-d472-40e1-8a81-804e7b096856"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2c420c33-a6a3-491e-86b1-1c10a5d3d486"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("35a2e69a-8a82-48ad-94cc-aca09a8a0029"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("3c2d6b3c-ceed-4415-85bc-26254d2ea2f0"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("4783f1d4-589f-40e0-a95b-1a6d2eecca99"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("53103ef1-c537-44c4-a2d6-f4dcd14389c9"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5a451cd7-55c8-4a4f-82ee-3a46960884ef"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5ba45fb7-b1ee-4c34-9ee9-ecc351388333"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("82659287-3460-4b6a-9f2a-3f77308dffe8"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("9c35bed6-334d-4d7c-b609-5d4eb7966156"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("b40bd330-2d25-4d42-a47c-fd87806fd294"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("c7f7e60a-c7fb-48be-bceb-4844b829789f"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("cf0ba388-40a5-4b12-b8da-934c99a69242"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("cf23c561-fa74-4e45-863f-93648415eb7c"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("dd0336e9-29cf-4bf4-8ada-40d8516c26d2"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e54c4658-b109-4f78-99b5-5a3399d83d7e"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("fb828dd5-79af-44b0-8b32-23aefe2ad3be"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("677155d2-ccf2-4571-8e03-7dc91e1a68c1"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("73e84c15-17df-44b9-8a71-cf194cbaa076"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("4fe44215-f428-45f9-9c90-02cd90709247"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("2e38b894-7662-4a61-9aed-c41a26f3f5f8"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("63da5972-4985-4743-ad7c-c346f5f45509"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("a7251b2a-e744-40d3-9433-639488b9115c"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("621b0673-df6b-4379-a682-a22f9950b4bb"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("1de58011-3d57-4af3-805d-b2303f760439"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("4af643d6-2ab0-489b-90ec-4c082c85d210"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("51f0466c-216a-42ca-abae-29413b24eff0"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("b10b78c3-aba5-4fe0-b0e5-ab580e064264"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("58fc3ce5-a520-44bc-be6e-e68a19764dff"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("12efc9ae-2682-4b58-b8bb-e2b640042efb"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("428aafac-0a63-4e41-92f3-9abd88700e97"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("cf03332a-c0dd-47b8-a536-3aa652002844"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("ecdd700e-132c-45ba-9211-9f1b997d65ed"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("c348bdc6-a27b-492e-9584-e1a201a4baf5"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("e575cd90-1a36-4c60-8f90-349f1c5f21e6"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("6288740e-5eb5-4cf5-8efa-2dc0633a9547"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("af6e65f5-063e-48bd-85d4-66663b45c15f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("189ab96a-cd15-4465-bc12-665f9bd085bc"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1c683e04-2a68-40cc-aefe-741364a6b582"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4559b6a8-c497-472e-a509-71338da8c9bc"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5d964655-f294-4edc-ba66-cc165343fe54"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("85eff550-5fce-42b0-b6c4-55bf5b64a52d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("939ac4c3-44e3-4161-9708-1681a1d5b7d0"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b71664ea-2067-40f2-a00d-8dd048fe2bbd"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d8c090ad-9a85-4fea-b5fd-838472f7c8d2"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e9d9a4e0-6aac-4828-822c-9b9691869e63"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e1e369a0-837a-4b00-867c-1c92ad48ab6d"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8776b7ae-99e0-4ffc-a61e-400356fddc60"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("6008c7ab-0a43-4f51-95dd-90d6c1ec4ac0"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("9327ae0a-fb40-4efd-ace0-39db84cf2733"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("15485a28-2e19-4573-b541-dfac118c87a2"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("c0a24929-6fdd-4e61-9204-783afa9ab13e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("aaa3d746-2c96-4d2d-9215-3d405ba14094"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1929a7ca-fe17-4e1e-96c8-339dc8d7ddc0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8f566f1c-757a-404c-8892-d5bb564a7f65"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ecb35c68-ed29-4643-9f7e-928204597d51"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("d2268237-fd0b-4699-89f3-2fd8def446c4"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("d7dc9c2c-99b8-41b9-8528-124ac94c2b2f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("eac5d8b1-0db9-4516-bf59-40885cefd38b"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("896bd1d0-4b98-442e-bb2f-dbc3b3b570bf"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("d43f6a8b-9bbc-44ff-830e-8cb2674df1fd"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("772073dd-5fbe-48f4-89d9-36662e2077ed"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("52f92961-584c-4c90-9ad4-669d9e4358ff"));

            migrationBuilder.DropColumn(
                name: "CurrentScore",
                table: "tblPuzzleStorages");

            migrationBuilder.DropColumn(
                name: "FilledCells",
                table: "tblPuzzleStorages");

            migrationBuilder.DropColumn(
                name: "MarkedCells",
                table: "tblPuzzleStorages");

            migrationBuilder.DropColumn(
                name: "Mistakes",
                table: "tblPuzzleStorages");

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("11b6d01a-a37b-44b0-907f-f8cc561e1c45"), 72, 69, "69-72" },
                    { new Guid("24f988a3-4b28-45a0-a8ac-c500360f736c"), 32, 29, "29-32" },
                    { new Guid("3630d27b-e0ef-40a7-92f8-429707f0d18a"), 100, 97, "97-100" },
                    { new Guid("42006b7b-a0ad-46b8-9344-8978c6eca63b"), 24, 21, "21-24" },
                    { new Guid("45c783f5-61cf-49d4-af83-1b1ab855e1fe"), 16, 13, "13-16" },
                    { new Guid("4e277d22-082c-489f-9221-fdccee4c8274"), 76, 73, "73-76" },
                    { new Guid("505899d0-a8b9-40a0-ae2a-f6038a43d1f8"), 12, 9, "9-12" },
                    { new Guid("56e01c76-3a3c-4db4-b655-eee142ee999d"), 8, 5, "5-8" },
                    { new Guid("58323a1b-5571-422b-9e59-65e3a77c17f8"), 56, 53, "53-56" },
                    { new Guid("5d65bb87-5f06-4747-802d-4b6d23658bd4"), 20, 17, "17-20" },
                    { new Guid("686d2e07-079f-429f-bd53-a793894a116a"), 4, 0, "0-4" },
                    { new Guid("6b67d0cd-b0e3-41d0-a889-5f6db1c61b50"), 64, 61, "61-64" },
                    { new Guid("6f677c45-d63c-4e57-89e7-22291d65686c"), 28, 25, "25-28" },
                    { new Guid("7373d446-cf1e-43f1-bc33-ccd173bf6dd4"), 60, 57, "57-60" },
                    { new Guid("75be1b53-dce7-41a8-88aa-5fd2ded7d931"), 40, 37, "37-40" },
                    { new Guid("7a137e80-8516-40e1-b833-9371e2424001"), 52, 49, "49-52" },
                    { new Guid("8506e703-f719-4de7-9e44-da9e64ab81be"), 44, 41, "41-44" },
                    { new Guid("9f3e2c8d-0ac0-44b9-9424-76ab94da3a01"), 84, 81, "81-84" },
                    { new Guid("aba8ad5d-5868-42d7-923d-0aa902d7b25b"), 96, 93, "93-96" },
                    { new Guid("b3c58de3-68e2-406b-98c5-8d479debfe00"), 88, 85, "85-88" },
                    { new Guid("cb85d3b7-0323-4dd8-ad6c-d5ecc9b97f2d"), 36, 33, "33-36" },
                    { new Guid("d4581a42-8369-4d88-8af0-010c53fd9c3b"), 80, 77, "77-80" },
                    { new Guid("e6aa1fa6-5fb5-4f5f-87b1-09160834f41f"), 92, 89, "89-92" },
                    { new Guid("eb236947-a17f-43c6-9348-5767cb8c89a1"), 48, 45, "45-48" },
                    { new Guid("f9d80a3d-6f9e-4462-9426-a1bc41c29599"), 68, 65, "65-68" }
                });

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 1,
                column: "Id",
                value: new Guid("972056a9-d131-4281-b69b-16438e11f9d5"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 2,
                column: "Id",
                value: new Guid("73a88252-68cc-4282-891f-67b59fe7bb0c"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 3,
                column: "Id",
                value: new Guid("1155559c-f609-4174-ad72-b1c749776456"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 4,
                column: "Id",
                value: new Guid("474504c5-94cf-4089-8fde-2abd9bd9e0d5"));

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("28e0b9d0-65ea-4884-8034-3edd5b3dd649"), 2 },
                    { new Guid("8276aad8-e9f0-4d09-b441-43c5382df020"), 3 },
                    { new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1 }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("4013e762-a7b0-444e-a878-cd6d78f8ed1d"), "HoldingForTournament" },
                    { new Guid("7c7024de-316b-4558-8abf-092899a427db"), "Active" },
                    { new Guid("c93f4698-d0b6-4b3b-9142-cd1d6b8b343c"), "Inactive" },
                    { new Guid("cd6492e9-5187-4f35-a306-d94a7d5eab6b"), "Cancelled" },
                    { new Guid("d5b1333b-83cd-4f24-9a8e-bf76c82219cd"), "Suspended" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("0624692f-4ec0-4b73-b1a7-58aad2d5048a"), "Completed" },
                    { new Guid("61a473cf-4f2d-4036-8c20-238d4435e502"), "Cancelled" },
                    { new Guid("6a3d05f5-071c-4152-82e5-4aa5d236275c"), "Active" },
                    { new Guid("fd40ff30-4e50-4c62-a3db-afd59394b75f"), "Open" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("000673c0-8304-482c-a359-d41ec0b9ab37"), "10000-10099", 10099, 10000 },
                    { new Guid("00cf8ecd-ede9-4cbe-a72b-008b5ed53f1e"), "10400-10499", 10499, 10400 },
                    { new Guid("0541c00b-acab-445e-9912-53d045b3b1f6"), "10500-10599", 10599, 10500 },
                    { new Guid("1d89da19-8bba-47e6-b04a-531ea77d4507"), "11000-11099", 11099, 11000 },
                    { new Guid("1ea4a086-5237-4dbc-b1d8-8e28ec6c1c03"), "10800-10899", 10899, 10800 },
                    { new Guid("4fc5b764-8ba3-4a56-bf67-aa22faeebc91"), "10600-10699", 10699, 10600 },
                    { new Guid("76322627-7d38-40fa-b3b7-3a0ce8ee17bb"), "10300-10399", 10399, 10300 },
                    { new Guid("86ce624f-e1a7-4260-b000-1013ee0163b1"), "10100-10199", 10199, 10100 },
                    { new Guid("8e315140-79c2-439a-a87c-e21392e1cd4f"), "10200-10299", 10299, 10200 },
                    { new Guid("90b26b2b-2fbf-4058-bd6f-167cdbd14cb5"), "10700-10799", 10799, 10700 },
                    { new Guid("b1023184-b005-4231-9853-62352d0ba073"), "10900-10999", 10999, 10900 },
                    { new Guid("c83f933d-4d8a-494b-a162-3c1ad2c15708"), "11100-11199", 11199, 11100 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("11fdd76a-0a3d-4aa2-a829-7150f40a283d"), new Guid("56e01c76-3a3c-4db4-b655-eee142ee999d"), new Guid("000673c0-8304-482c-a359-d41ec0b9ab37") },
                    { new Guid("345b976d-1b9f-4431-bb8a-3fb6c95f506b"), new Guid("45c783f5-61cf-49d4-af83-1b1ab855e1fe"), new Guid("86ce624f-e1a7-4260-b000-1013ee0163b1") },
                    { new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"), new Guid("505899d0-a8b9-40a0-ae2a-f6038a43d1f8"), new Guid("8e315140-79c2-439a-a87c-e21392e1cd4f") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 1 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 1 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 1 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 1 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 1 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 1 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 1 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 1 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 1 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, 0 },
                    { 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 2, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 3, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 4, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 5, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 6, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 7, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 8, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 0 },
                    { 9, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("1c8347da-748f-4451-b309-aeca0c53a6b1"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, "1" },
                    { new Guid("34a04705-66a6-486a-8f29-a9a0aff81f65"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, "1" },
                    { new Guid("3c048ad4-f2c5-4093-891b-409cfd0cac12"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 1, "1" },
                    { new Guid("3e334500-531c-4b75-b311-b805c5378996"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, "1" },
                    { new Guid("5e53f826-c188-47cc-8533-1775161faab0"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, "1" },
                    { new Guid("625e647c-e8ec-4819-9085-fc8d288ed900"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, "1" },
                    { new Guid("7a8ff1bd-b5fa-4a65-a198-3e45b5619815"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, "1" },
                    { new Guid("8063e715-7dea-468b-8e7b-287ca79be4ee"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 8, "1" },
                    { new Guid("899c4c11-1507-447b-b6f1-a839073318d0"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 2, "1" },
                    { new Guid("8b62160c-559a-4e56-890e-10b140a703d6"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, "1" },
                    { new Guid("8e23f0a5-a947-4aeb-88c7-3e427f16902a"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, "1" },
                    { new Guid("bddebfd8-7964-4350-bed4-5cd6541853e4"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, "1" },
                    { new Guid("be92db69-e502-40f0-ab4e-7038ce4ad4bf"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, "1" },
                    { new Guid("c5d0ac08-80f3-4e12-9699-e30bc29dd377"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 0, "1" },
                    { new Guid("d0ddd290-7014-479b-9339-2989f922a5eb"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 6, "1" },
                    { new Guid("d88feffd-73a3-45cd-b9b4-0019459908f8"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 9, "1" },
                    { new Guid("ddd6ef85-d889-4347-937c-ffd784d45ce3"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 3, "1" },
                    { new Guid("ded7e84f-9428-4913-b262-ff99aa94c6a3"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 7, "1" },
                    { new Guid("e62f8461-06ce-4b47-93c3-84916f11d1d7"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 5, "1" },
                    { new Guid("fc529303-8cc8-43cd-8434-767b7c73e0a0"), 0, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), 4, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "DifficultyId", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("e91c78a9-290d-4143-aa66-f47ad66e6f4e"), 1, new Guid("8f902017-77e1-477d-b0e4-e4db04b04b51"), false, 0, 10, new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("23468745-7a92-40da-a909-ac1a5deff029"), new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"), new DateTime(2026, 4, 28, 13, 9, 43, 303, DateTimeKind.Local).AddTicks(8876), new DateTime(2026, 5, 12, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(5196), 10, 0m, new DateTime(2026, 4, 28, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(4518), 0, new Guid("6a3d05f5-071c-4152-82e5-4aa5d236275c") },
                    { new Guid("c2229a46-efe5-4d7c-b714-bdb4adae49f2"), new Guid("11fdd76a-0a3d-4aa2-a829-7150f40a283d"), new DateTime(2026, 4, 28, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6637), new DateTime(2026, 5, 12, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6651), 10, 70m, new DateTime(2026, 4, 28, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6648), 0, new Guid("6a3d05f5-071c-4152-82e5-4aa5d236275c") },
                    { new Guid("cd2834c5-9495-4e4e-b22e-1adc8117cf74"), new Guid("11fdd76a-0a3d-4aa2-a829-7150f40a283d"), new DateTime(2026, 4, 28, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6656), new DateTime(2026, 5, 12, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6659), 10, 70m, new DateTime(2026, 4, 28, 13, 9, 43, 307, DateTimeKind.Local).AddTicks(6658), 0, new Guid("6a3d05f5-071c-4152-82e5-4aa5d236275c") }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("45f31085-0767-40c4-a02e-58e8818059a4"), 26, new Guid("6f677c45-d63c-4e57-89e7-22291d65686c"), new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"), new DateOnly(2000, 1, 1), 0, "alpha@test.com", null, 4, new Guid("23468745-7a92-40da-a909-ac1a5deff029"), "Alpha", 90210, new Guid("8e315140-79c2-439a-a87c-e21392e1cd4f"), "YxhVOJnarilBcYwCUIru6TivGhw=" },
                    { new Guid("778c0523-5e06-4076-a5b2-6c4079d167c8"), 40, new Guid("42006b7b-a0ad-46b8-9344-8978c6eca63b"), new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"), new DateOnly(1985, 10, 1), 0, "charlie@test.com", null, 2, new Guid("23468745-7a92-40da-a909-ac1a5deff029"), "Charlie", 10001, new Guid("86ce624f-e1a7-4260-b000-1013ee0163b1"), "hashed" },
                    { new Guid("fe281d94-1da4-4ef4-9d71-ff1c4e1c56ae"), 15, new Guid("45c783f5-61cf-49d4-af83-1b1ab855e1fe"), new Guid("64b48667-7bee-4bb2-879a-b296bdcba6a0"), new DateOnly(2010, 5, 1), 0, "bravo@test.com", null, 1, new Guid("23468745-7a92-40da-a909-ac1a5deff029"), "Bravo", 15000, new Guid("000673c0-8304-482c-a359-d41ec0b9ab37"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("2b0a4e4b-8ab3-4997-b276-1331b40375c0"), 45m, 1, new Guid("23468745-7a92-40da-a909-ac1a5deff029") },
                    { new Guid("670ee1af-bb10-4fe7-bb97-0b54254b9a79"), 10m, 2, new Guid("23468745-7a92-40da-a909-ac1a5deff029") },
                    { new Guid("e6bf882e-2a89-49b9-b23b-36dcaead0657"), 5m, 3, new Guid("23468745-7a92-40da-a909-ac1a5deff029") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "DifficultyId", "IsActive", "PlayerId", "PuzzleId" },
                values: new object[] { new Guid("600e53fe-eccf-4ea1-ab72-4b11b2eeec77"), 1, true, new Guid("45f31085-0767-40c4-a02e-58e8818059a4"), new Guid("e91c78a9-290d-4143-aa66-f47ad66e6f4e") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("92bb40fa-8416-43d9-baef-9f83dd8f2990"), true, new DateTime(2026, 4, 28, 18, 9, 43, 382, DateTimeKind.Utc).AddTicks(4880), null, null, new Guid("45f31085-0767-40c4-a02e-58e8818059a4"), new DateTime(2026, 3, 28, 13, 9, 43, 382, DateTimeKind.Local).AddTicks(6135), new Guid("7c7024de-316b-4558-8abf-092899a427db") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("108c5772-45f2-440b-87f3-123b0f0a3908"), false, new DateTime(2026, 4, 28, 13, 9, 43, 395, DateTimeKind.Local).AddTicks(2151), new Guid("45f31085-0767-40c4-a02e-58e8818059a4"), new Guid("e91c78a9-290d-4143-aa66-f47ad66e6f4e"), new DateTime(2026, 4, 28, 13, 4, 43, 395, DateTimeKind.Local).AddTicks(1186) });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("4b6228be-4394-48d9-b8d8-0a1fe555d414"), 50.0, new DateTime(2026, 4, 28, 13, 9, 43, 379, DateTimeKind.Local).AddTicks(9668), 200.0, 10.0, new Guid("fe281d94-1da4-4ef4-9d71-ff1c4e1c56ae") },
                    { new Guid("533dcb23-c288-4804-ac40-4b28b94a16b6"), 100.0, new DateTime(2026, 4, 28, 13, 9, 43, 379, DateTimeKind.Local).AddTicks(9021), 500.0, 20.0, new Guid("45f31085-0767-40c4-a02e-58e8818059a4") }
                });
        }
    }
}
