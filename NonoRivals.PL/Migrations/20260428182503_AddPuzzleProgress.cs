using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class AddPuzzleProgress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
