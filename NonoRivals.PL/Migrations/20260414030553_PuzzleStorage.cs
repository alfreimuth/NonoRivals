using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class PuzzleStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0fdceb90-d0ae-4235-bdbe-fd09a0b007de"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("111d95ca-94b7-40f2-8b87-d4c434710b53"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("177823ea-9a3e-4b47-b1b0-fde20986cfc4"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1b5294e1-a03c-40b5-8f3e-cdfd7f672b1b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1b6cbc59-03a6-4292-b93d-cd9722d77bd6"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("299bf47c-3ff1-4cd9-8dae-303379e450d3"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("39a6dc90-aac3-49c8-969a-aa4417118366"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("450d2170-0957-4541-aa1e-9245522dde31"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("484a121c-650f-4e19-9b8a-453002407290"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("61e4614a-e114-42f4-8b36-ca7b333eddda"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("69f00487-f1bd-4596-bd3d-df630cb60bcb"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("abe8138f-7645-4c73-b5fd-a0ac14b1c8fe"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b2eee4bf-2160-4b83-9748-2548e6f474e0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b409239c-20a6-454f-9193-a289cfb0f723"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b69abe8b-7bac-47da-bf34-003c0396c6d6"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bcc056c4-e9aa-49f5-851a-b88c50674b33"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("dc6cc4a3-b812-4e9f-a222-6f755a0eeda1"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e89ceea6-aa2c-46ec-9ad8-8f0016ad07a7"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f24de755-27d0-4813-98b1-c204e23453ca"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("fa1b7dd1-ac7e-4103-bd4e-4368a0910dfc"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("016f75fc-30ce-432a-9f07-c02861e0fc4f"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("040e0624-4d31-4e9e-87f7-7a0c3b7d063b"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("1453c2ea-39ba-4a24-b80a-daa2251942f4"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("18eb02c2-544c-4177-bccd-a18ed3e82e8b"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("1b5876f7-3945-47d9-a2d8-620ea89d8db7"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2a526c7f-160c-471b-b553-fe4b4285bb16"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2ea178ab-cf45-4257-ba15-823f22a9343f"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2f60d589-f175-4eb1-bf2c-7ed49e26fe84"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("3c0e62e6-2dce-4ecf-b6b9-b67fe6e07def"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("4f44976e-67f9-472d-9a02-56dd2541c7b2"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5902a811-66cb-4a3d-8bf7-a831b9454822"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5b39d7e5-b1c9-47b7-b66e-c24469b1d7da"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5e0fd97a-9673-4dc6-8e43-6535c0f68cbf"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("610ec034-bfed-4f42-8a97-7501c1cf4317"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("92e8356a-5664-46eb-b56f-b1a649a58a08"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("a73f4cd5-5836-4fea-9dcb-1fd5167531a1"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("af72f976-5106-4041-9616-af002e1cd47e"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("c693685f-eb07-4255-806f-06c19471b736"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("fa6986f8-7eb2-4f31-8bb7-b562c65e1631"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("fce38ee1-2e92-4407-93ee-95bc83484845"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("f4e53544-10f5-47ac-adc0-0dfc5a73f1af"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("8f48990b-ec2a-4dbc-addf-6798806612c9"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("d7dc79e4-a36c-49bf-b67f-d570d742ba9f"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("21874dc0-d5f9-4ee3-9165-1927ef1d7959"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("1bc666fd-8320-453b-9aa2-fd59a1b6908f"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("6b249dd3-22bc-4545-9595-47b976dde7c8"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("6babbe98-b841-4fde-a5ad-54cb7122295c"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("c157f4cc-75c1-4153-bbf0-478abd9f3d67"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("daed8d61-d7a8-43e0-888d-0d106a88d0cb"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("ea5d1b7b-a039-437e-8fed-bc6bed64e6bc"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("fc3e2d07-5635-404c-8f49-e3c49ad947a0"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("63ca8b1e-9a3b-4b29-bac2-3c8b21c6e816"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("a49d747a-c09c-4c79-918d-311e2c0dc71d"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("384a4f08-beac-4ad6-81e4-f291f49d73fd"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("90a8a8bf-cc51-424f-8101-a0d2d38eab96"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("d635d2b3-fa32-4ef1-9108-f0018448ac10"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("8f94550a-6763-4a7e-9a7f-30d905d33dd7"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("dbceb18e-1521-4555-ad57-00c6b35d36f8"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("0616a1ea-47f5-4be7-a417-0f2547be76f8"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("be2c5636-3c96-4f7b-8b5d-e605cf56445b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("21e9206e-7d13-49ce-a669-9d492087d03d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3162e4b6-d4eb-4b01-8a89-1bda1f8360f4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("340535bf-b7ec-4676-b19b-6b11422daa5c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3929c3ec-9bf7-41c2-bfcf-9549f8c49e0b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("571c91f3-d891-4eb7-97ce-f0adf66508df"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6a290506-c1c3-47ff-a61c-c0efc76c90c4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6e064837-b9f7-44cf-853c-4ee871ad97d6"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b8711aa7-5dc4-4ab6-9a6b-29a36cacdaa0"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d3403fab-4f44-4810-b340-ea34a5295952"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("60c639f7-a07c-459c-bd9e-8c9312100192"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2fa930dd-49a8-4099-a6b4-9b29cfe0e285"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("43f59cd4-8a5c-42f9-b2ab-1c8fe2b7b47b"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("5f3c7bf4-6719-4fe8-bd11-e886e0502172"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("d8e85710-48f0-4821-ad7e-accf555bfb36"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("2c471829-cd1c-4880-b123-cfd4116a978f"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("5113370e-9261-4b8a-accf-9268edd0bded"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("4b79c92d-621f-41a2-bc37-f72c79625486"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("46c576f1-9d8a-4c9d-8afc-c2fe130f52d8"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9a6425a0-f740-4b44-ab3c-86e3b88cb443"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("3fab89aa-1c55-45f1-adac-012b1dbef896"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("b2758f50-d298-43bf-a8aa-9733d2673907"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7ca0318a-b6fb-4346-a297-675dc6a3ba18"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9e3a24ec-155f-4b17-a4b4-269aa6cf8ca7"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("802a21db-9073-438a-b1ef-b677243d6b01"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("71f19065-ef2a-479e-96ff-b10be30c9d16"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d2a612eb-9efa-4f47-beb0-176e8c384b37"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("92f6882d-5b24-486d-ab92-d8ae6a7b7df2"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e292b32c-7ff4-4efb-bd75-268d1215aba3"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("64e46f37-5310-4e2f-8832-a25e4ee23326"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0a1c96fe-8935-4d22-a88e-2e5d57c25742"));

            migrationBuilder.AddColumn<Guid>(
                name: "PuzzleId",
                table: "tblPuzzleStorages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("004cc58e-72b2-4e48-aa2d-d6317d3c4194"), 100, 97, "97-100" },
                    { new Guid("08f126c7-1067-45dd-8c41-e32209bc3321"), 88, 85, "85-88" },
                    { new Guid("0cae93dd-05d8-4b60-af2d-a7f4b117d7e0"), 60, 57, "57-60" },
                    { new Guid("119dad18-2c91-4711-a0a9-6064bd89cd49"), 44, 41, "41-44" },
                    { new Guid("1a31929f-073e-498b-80c3-770050e68233"), 84, 81, "81-84" },
                    { new Guid("1da31b28-1685-465c-be32-e80c6d92e847"), 40, 37, "37-40" },
                    { new Guid("1fd7c2eb-c0bf-40d4-aca0-6a9039b1ed98"), 64, 61, "61-64" },
                    { new Guid("22a74686-593b-4c46-b42a-f46e3a1468e9"), 68, 65, "65-68" },
                    { new Guid("2ccf2f7d-ebfa-4987-b9a8-80539b686b9b"), 56, 53, "53-56" },
                    { new Guid("42b49326-a364-4e79-b5ef-1ab375c95031"), 76, 73, "73-76" },
                    { new Guid("55f65379-cf73-4d42-bfd3-e2a88b7fbe0c"), 12, 9, "9-12" },
                    { new Guid("65eb4909-5f5b-4196-ad15-5bc6563210f2"), 24, 21, "21-24" },
                    { new Guid("6b11923c-f71b-4745-a9c1-f27d9f65aa38"), 20, 17, "17-20" },
                    { new Guid("6b636bc6-d1ea-4f43-81af-c3c4c5056938"), 52, 49, "49-52" },
                    { new Guid("756ca325-1437-4ccb-8e05-7c0facd85d2d"), 16, 13, "13-16" },
                    { new Guid("91a0f196-c449-4d91-81a0-29fb01e7532b"), 28, 25, "25-28" },
                    { new Guid("a454acd5-eb00-4259-b5e2-30d0934f11ed"), 80, 77, "77-80" },
                    { new Guid("b4894971-ea40-4a88-86ec-224b984d97db"), 72, 69, "69-72" },
                    { new Guid("ba3993ad-ae01-4485-be24-2923992cb719"), 92, 89, "89-92" },
                    { new Guid("c1cfb7e0-d62e-4abf-9c28-bf352db09f53"), 48, 45, "45-48" },
                    { new Guid("c9f38571-ff9f-4a8b-98ef-472e107a6d80"), 36, 33, "33-36" },
                    { new Guid("dab8bb1a-de0a-42ff-bc79-8d4a5afcc612"), 4, 0, "0-4" },
                    { new Guid("dcf1394c-b5c6-48f0-b56e-341f4eb59f87"), 32, 29, "29-32" },
                    { new Guid("e3d116ff-fd82-42a5-83f2-0f1ca152d42f"), 96, 93, "93-96" },
                    { new Guid("e936978d-d547-41c5-bf0e-256a7a303de9"), 8, 5, "5-8" }
                });

            migrationBuilder.InsertData(
                table: "tblDifficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("03cf1dc3-ee6f-4a4e-8191-5918fc0ed999"), "Easy" },
                    { new Guid("043cdd23-77a4-4f98-a05c-018299e3baeb"), "Hard" },
                    { new Guid("4dde5536-01c2-4c80-bf7f-79b5a13f4754"), "Medium" },
                    { new Guid("d9516485-79c9-4729-90cc-6e7f7a723c0e"), "Practice" }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("29aa5b3f-bfcc-4572-8890-01d227d0a514"), "Active" },
                    { new Guid("31c85287-2d05-4322-85e0-aea470bf349c"), "Inactive" },
                    { new Guid("92b3e8ce-ecff-452a-a164-2d5af700d29e"), "Cancelled" },
                    { new Guid("9f0f3b1c-3108-4ea7-8f81-a87b9058e68a"), "Suspended" },
                    { new Guid("b692c50c-704c-4583-bc0a-484e3267847d"), "HoldingForTournament" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("2b9b92f8-d27c-44d9-8373-c5396e1eb79c"), "Completed" },
                    { new Guid("4ad2dd5a-751a-4792-83d1-ff052c086c99"), "Open" },
                    { new Guid("7bf5c535-4620-4e96-a18a-33a816cccc5c"), "Cancelled" },
                    { new Guid("b4fdc335-6482-429b-962b-c37249889b79"), "Active" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("143b9248-2d10-43bb-9ef8-5f73d41573df"), "10100-10199", 10199, 10100 },
                    { new Guid("36d9c23b-2d10-4c1e-a800-13376a2beaa7"), "10200-10299", 10299, 10200 },
                    { new Guid("5c0da1ec-3ae1-4647-842c-d871fd6ed950"), "10000-10099", 10099, 10000 },
                    { new Guid("62598a54-a958-4609-944e-5515489d6099"), "10800-10899", 10899, 10800 },
                    { new Guid("85abef5c-7631-4753-bae7-1a53f63c0de4"), "10600-10699", 10699, 10600 },
                    { new Guid("8a95a94e-5e87-4d61-a6e6-9254f517de36"), "11100-11199", 11199, 11100 },
                    { new Guid("ad93cd7b-23ce-4dc9-b69e-eac3ac499f0f"), "11000-11099", 11099, 11000 },
                    { new Guid("dd0dd536-98b4-468e-a9e5-3924314c6980"), "10900-10999", 10999, 10900 },
                    { new Guid("dfb78d4e-9888-46af-81da-ac627bf52e4d"), "10400-10499", 10499, 10400 },
                    { new Guid("ec22c02e-a45b-4832-9e07-d940a2bcec26"), "10300-10399", 10399, 10300 },
                    { new Guid("ecfbb123-255c-4ba8-9ddc-e4f3126ecb51"), "10700-10799", 10799, 10700 },
                    { new Guid("ee017cce-c707-477e-b962-7ad36ac8b6f6"), "10500-10599", 10599, 10500 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("04f011ce-403e-4223-b770-5f5405783f96"), new Guid("e936978d-d547-41c5-bf0e-256a7a303de9"), new Guid("5c0da1ec-3ae1-4647-842c-d871fd6ed950") },
                    { new Guid("b0adf53e-77a2-4eed-aaf8-7c82d8c85770"), new Guid("756ca325-1437-4ccb-8e05-7c0facd85d2d"), new Guid("143b9248-2d10-43bb-9ef8-5f73d41573df") },
                    { new Guid("e6a35cf9-d180-4fa3-8327-0066a4dfc504"), new Guid("55f65379-cf73-4d42-bfd3-e2a88b7fbe0c"), new Guid("36d9c23b-2d10-4c1e-a800-13376a2beaa7") }
                });

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("4aefb14b-2016-4c0c-a16c-9e328a0152ed"), new Guid("4dde5536-01c2-4c80-bf7f-79b5a13f4754") },
                    { new Guid("615ccef0-8f83-44ae-b6cf-06f2a41b6c95"), new Guid("03cf1dc3-ee6f-4a4e-8191-5918fc0ed999") },
                    { new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), new Guid("d9516485-79c9-4729-90cc-6e7f7a723c0e") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, 1 },
                    { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, 0 },
                    { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, 0 },
                    { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, 0 },
                    { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, 0 },
                    { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, 0 },
                    { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, 0 },
                    { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, 0 },
                    { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, 0 },
                    { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, 0 },
                    { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, 0 },
                    { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, 1 },
                    { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, 0 },
                    { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, 0 },
                    { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, 0 },
                    { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, 0 },
                    { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, 0 },
                    { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, 0 },
                    { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, 0 },
                    { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, 0 },
                    { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, 0 },
                    { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, 0 },
                    { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, 1 },
                    { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, 0 },
                    { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, 0 },
                    { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, 0 },
                    { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, 0 },
                    { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, 0 },
                    { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, 0 },
                    { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, 0 },
                    { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, 0 },
                    { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, 0 },
                    { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, 0 },
                    { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, 1 },
                    { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, 0 },
                    { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, 0 },
                    { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, 0 },
                    { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, 0 },
                    { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, 0 },
                    { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, 0 },
                    { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, 0 },
                    { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, 0 },
                    { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, 0 },
                    { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, 0 },
                    { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, 1 },
                    { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, 0 },
                    { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, 0 },
                    { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, 0 },
                    { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, 0 },
                    { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, 0 },
                    { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, 0 },
                    { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, 0 },
                    { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, 0 },
                    { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, 0 },
                    { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, 0 },
                    { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, 1 },
                    { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, 0 },
                    { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, 0 },
                    { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, 0 },
                    { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, 0 },
                    { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, 0 },
                    { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, 0 },
                    { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, 0 },
                    { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, 0 },
                    { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, 0 },
                    { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, 0 },
                    { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, 1 },
                    { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, 0 },
                    { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, 0 },
                    { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, 0 },
                    { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, 0 },
                    { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, 0 },
                    { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, 0 },
                    { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, 0 },
                    { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, 0 },
                    { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, 0 },
                    { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, 0 },
                    { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, 1 },
                    { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, 0 },
                    { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, 0 },
                    { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, 0 },
                    { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, 0 },
                    { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, 0 },
                    { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, 0 },
                    { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, 0 },
                    { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, 0 },
                    { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, 0 },
                    { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, 0 },
                    { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, 1 },
                    { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, 0 },
                    { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, 0 },
                    { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, 0 },
                    { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, 0 },
                    { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, 0 },
                    { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, 0 },
                    { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, 0 },
                    { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, 0 },
                    { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, 0 },
                    { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, 0 },
                    { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("039e5aaa-80e5-45eb-b7d5-5ec40677bdf2"), 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, "1" },
                    { new Guid("296d79a1-8e0e-49b7-b287-25cc524969fb"), 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, "1" },
                    { new Guid("39d6fada-2a84-44d5-a43f-9716f93619ad"), 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, "1" },
                    { new Guid("40730966-20e2-495c-abcf-40baa2a048a1"), 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, "1" },
                    { new Guid("4f7a3ac0-9c8e-4b9e-a1a8-146e623a3998"), 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, "1" },
                    { new Guid("5295e785-0b4a-4ccd-8e74-7d14ec2d27bf"), 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, "1" },
                    { new Guid("5ae8809e-70cc-4410-919a-222363601687"), 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5, "1" },
                    { new Guid("6c5f46f7-dd7b-481f-9ae4-e85708515a82"), 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4, "1" },
                    { new Guid("8cd98e98-4f9e-4b03-bf98-5dd1368431ff"), 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, "1" },
                    { new Guid("938e16c8-c5d8-43b0-8e85-80c846fd20b4"), 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, "1" },
                    { new Guid("962e6b12-7b9b-4a46-b840-271f26785a40"), 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, "1" },
                    { new Guid("9761d8ad-6e35-4638-874a-d2cdbc2ebf8c"), 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9, "1" },
                    { new Guid("a858fb42-eb3f-43a0-b2b0-b39430bcecbf"), 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8, "1" },
                    { new Guid("bc31b0d4-a9b9-4a99-9375-027a4c58e377"), 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1, "1" },
                    { new Guid("c4753558-b7fd-4d89-91e1-210150ea01cd"), 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7, "1" },
                    { new Guid("e405b745-4ace-4067-a3b0-6978bcc595a7"), 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, "1" },
                    { new Guid("e6b39517-c16a-4437-95b5-585172fc96cf"), 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3, "1" },
                    { new Guid("e9fc6f4b-4e7c-4a35-96ff-b71f359e6fe6"), 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0, "1" },
                    { new Guid("ef32f9a2-a736-42ef-ad06-4997070a209b"), 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2, "1" },
                    { new Guid("f2756fa7-fa3a-423e-81b0-051046f448a3"), 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("195277d9-dc03-4524-9582-5a304a125a02"), 40, new Guid("65eb4909-5f5b-4196-ad15-5bc6563210f2"), new Guid("b0adf53e-77a2-4eed-aaf8-7c82d8c85770"), new DateOnly(1985, 10, 1), 120, "charlie@test.com", null, 2, null, "Charlie", 10001, new Guid("143b9248-2d10-43bb-9ef8-5f73d41573df"), "YxhVOJnarilBcYwCUIru6TivGhw=" },
                    { new Guid("5db7908a-3545-4d98-b837-bc7a6e51bac0"), 15, new Guid("756ca325-1437-4ccb-8e05-7c0facd85d2d"), new Guid("04f011ce-403e-4223-b770-5f5405783f96"), new DateOnly(2010, 5, 1), 90, "bravo@test.com", null, 1, null, "Bravo", 15000, new Guid("5c0da1ec-3ae1-4647-842c-d871fd6ed950"), "YxhVOJnarilBcYwCUIru6TivGhw=" },
                    { new Guid("9a130e12-54b4-4c6d-95e4-729aa3abd8a2"), 26, new Guid("91a0f196-c449-4d91-81a0-29fb01e7532b"), new Guid("e6a35cf9-d180-4fa3-8327-0066a4dfc504"), new DateOnly(2000, 1, 1), 150, "alpha@test.com", null, 4, null, "Alpha", 90210, new Guid("36d9c23b-2d10-4c1e-a800-13376a2beaa7"), "YxhVOJnarilBcYwCUIru6TivGhw=" }
                });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("07f3c443-58e5-4a27-9411-6a5b6ccd0e8d"), new Guid("04f011ce-403e-4223-b770-5f5405783f96"), new DateTime(2026, 4, 13, 22, 5, 52, 589, DateTimeKind.Local).AddTicks(9339), new DateTime(2026, 4, 27, 22, 5, 52, 589, DateTimeKind.Local).AddTicks(9341), 10, 70m, new DateTime(2026, 4, 13, 22, 5, 52, 589, DateTimeKind.Local).AddTicks(9340), 0, new Guid("b4fdc335-6482-429b-962b-c37249889b79") },
                    { new Guid("32005054-f445-496f-a7ed-db0ecd952994"), new Guid("04f011ce-403e-4223-b770-5f5405783f96"), new DateTime(2026, 4, 13, 22, 5, 52, 589, DateTimeKind.Local).AddTicks(9330), new DateTime(2026, 4, 27, 22, 5, 52, 589, DateTimeKind.Local).AddTicks(9336), 10, 70m, new DateTime(2026, 4, 13, 22, 5, 52, 589, DateTimeKind.Local).AddTicks(9334), 0, new Guid("b4fdc335-6482-429b-962b-c37249889b79") },
                    { new Guid("7f7e4853-8db0-44a8-80e8-ca73bae93222"), new Guid("e6a35cf9-d180-4fa3-8327-0066a4dfc504"), new DateTime(2026, 4, 13, 22, 5, 52, 587, DateTimeKind.Local).AddTicks(5369), new DateTime(2026, 4, 27, 22, 5, 52, 589, DateTimeKind.Local).AddTicks(8734), 10000000, 0m, new DateTime(2026, 4, 13, 22, 5, 52, 589, DateTimeKind.Local).AddTicks(8487), 0, new Guid("b4fdc335-6482-429b-962b-c37249889b79") }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("4c62d01d-f094-4078-a55b-5e87462009c0"), 5m, 3, new Guid("7f7e4853-8db0-44a8-80e8-ca73bae93222") },
                    { new Guid("ac3bb03f-5af6-4ef0-ab97-ca6d932fcc74"), 45m, 1, new Guid("7f7e4853-8db0-44a8-80e8-ca73bae93222") },
                    { new Guid("f1723d01-d60e-4c26-a317-881baf6d463f"), 10m, 2, new Guid("7f7e4853-8db0-44a8-80e8-ca73bae93222") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "PlayerId", "PuzzleId" },
                values: new object[] { new Guid("2524df3e-768f-4914-ac42-a5ba5760a70e"), new Guid("9a130e12-54b4-4c6d-95e4-729aa3abd8a2"), new Guid("c64a6c63-d4e0-41e6-9aa7-1f230954a1db") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("3eaed2a9-a267-498c-8660-a68311da4bf4"), true, new DateTime(2026, 4, 14, 3, 5, 52, 622, DateTimeKind.Utc).AddTicks(6212), null, null, new Guid("9a130e12-54b4-4c6d-95e4-729aa3abd8a2"), new DateTime(2026, 3, 13, 22, 5, 52, 622, DateTimeKind.Local).AddTicks(6723), new Guid("29aa5b3f-bfcc-4572-8890-01d227d0a514") });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("03628696-5ec5-4ef4-b579-30638a9ad6b7"), 100.0, new DateTime(2026, 4, 13, 22, 5, 52, 620, DateTimeKind.Local).AddTicks(8076), 500.0, 20.0, new Guid("9a130e12-54b4-4c6d-95e4-729aa3abd8a2") },
                    { new Guid("febdd172-9745-4ec2-b1e1-99e707c198f1"), 50.0, new DateTime(2026, 4, 13, 22, 5, 52, 620, DateTimeKind.Local).AddTicks(8331), 200.0, 10.0, new Guid("5db7908a-3545-4d98-b837-bc7a6e51bac0") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("c64a6c63-d4e0-41e6-9aa7-1f230954a1db"), new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), false, 0, 10, new Guid("2524df3e-768f-4914-ac42-a5ba5760a70e") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("e2f1e05b-bc64-4b2f-89c5-dd7dc391ae3b"), false, new DateTime(2026, 4, 13, 22, 5, 52, 636, DateTimeKind.Local).AddTicks(9883), new Guid("9a130e12-54b4-4c6d-95e4-729aa3abd8a2"), new Guid("c64a6c63-d4e0-41e6-9aa7-1f230954a1db"), new DateTime(2026, 4, 13, 22, 0, 52, 636, DateTimeKind.Local).AddTicks(9623) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("004cc58e-72b2-4e48-aa2d-d6317d3c4194"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("08f126c7-1067-45dd-8c41-e32209bc3321"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0cae93dd-05d8-4b60-af2d-a7f4b117d7e0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("119dad18-2c91-4711-a0a9-6064bd89cd49"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1a31929f-073e-498b-80c3-770050e68233"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1da31b28-1685-465c-be32-e80c6d92e847"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1fd7c2eb-c0bf-40d4-aca0-6a9039b1ed98"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("22a74686-593b-4c46-b42a-f46e3a1468e9"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2ccf2f7d-ebfa-4987-b9a8-80539b686b9b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("42b49326-a364-4e79-b5ef-1ab375c95031"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6b11923c-f71b-4745-a9c1-f27d9f65aa38"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6b636bc6-d1ea-4f43-81af-c3c4c5056938"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a454acd5-eb00-4259-b5e2-30d0934f11ed"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b4894971-ea40-4a88-86ec-224b984d97db"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ba3993ad-ae01-4485-be24-2923992cb719"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c1cfb7e0-d62e-4abf-9c28-bf352db09f53"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c9f38571-ff9f-4a8b-98ef-472e107a6d80"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("dab8bb1a-de0a-42ff-bc79-8d4a5afcc612"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("dcf1394c-b5c6-48f0-b56e-341f4eb59f87"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e3d116ff-fd82-42a5-83f2-0f1ca152d42f"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("039e5aaa-80e5-45eb-b7d5-5ec40677bdf2"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("296d79a1-8e0e-49b7-b287-25cc524969fb"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("39d6fada-2a84-44d5-a43f-9716f93619ad"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("40730966-20e2-495c-abcf-40baa2a048a1"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("4f7a3ac0-9c8e-4b9e-a1a8-146e623a3998"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5295e785-0b4a-4ccd-8e74-7d14ec2d27bf"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5ae8809e-70cc-4410-919a-222363601687"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6c5f46f7-dd7b-481f-9ae4-e85708515a82"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8cd98e98-4f9e-4b03-bf98-5dd1368431ff"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("938e16c8-c5d8-43b0-8e85-80c846fd20b4"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("962e6b12-7b9b-4a46-b840-271f26785a40"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("9761d8ad-6e35-4638-874a-d2cdbc2ebf8c"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("a858fb42-eb3f-43a0-b2b0-b39430bcecbf"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("bc31b0d4-a9b9-4a99-9375-027a4c58e377"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("c4753558-b7fd-4d89-91e1-210150ea01cd"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e405b745-4ace-4067-a3b0-6978bcc595a7"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e6b39517-c16a-4437-95b5-585172fc96cf"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e9fc6f4b-4e7c-4a35-96ff-b71f359e6fe6"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("ef32f9a2-a736-42ef-ad06-4997070a209b"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("f2756fa7-fa3a-423e-81b0-051046f448a3"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("043cdd23-77a4-4f98-a05c-018299e3baeb"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("4aefb14b-2016-4c0c-a16c-9e328a0152ed"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("615ccef0-8f83-44ae-b6cf-06f2a41b6c95"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("195277d9-dc03-4524-9582-5a304a125a02"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("4c62d01d-f094-4078-a55b-5e87462009c0"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("ac3bb03f-5af6-4ef0-ab97-ca6d932fcc74"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("f1723d01-d60e-4c26-a317-881baf6d463f"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("31c85287-2d05-4322-85e0-aea470bf349c"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("92b3e8ce-ecff-452a-a164-2d5af700d29e"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("9f0f3b1c-3108-4ea7-8f81-a87b9058e68a"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("b692c50c-704c-4583-bc0a-484e3267847d"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("3eaed2a9-a267-498c-8660-a68311da4bf4"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("e2f1e05b-bc64-4b2f-89c5-dd7dc391ae3b"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("2b9b92f8-d27c-44d9-8373-c5396e1eb79c"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("4ad2dd5a-751a-4792-83d1-ff052c086c99"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("7bf5c535-4620-4e96-a18a-33a816cccc5c"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("07f3c443-58e5-4a27-9411-6a5b6ccd0e8d"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("32005054-f445-496f-a7ed-db0ecd952994"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("03628696-5ec5-4ef4-b579-30638a9ad6b7"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("febdd172-9745-4ec2-b1e1-99e707c198f1"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("62598a54-a958-4609-944e-5515489d6099"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("85abef5c-7631-4753-bae7-1a53f63c0de4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8a95a94e-5e87-4d61-a6e6-9254f517de36"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ad93cd7b-23ce-4dc9-b69e-eac3ac499f0f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("dd0dd536-98b4-468e-a9e5-3924314c6980"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("dfb78d4e-9888-46af-81da-ac627bf52e4d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ec22c02e-a45b-4832-9e07-d940a2bcec26"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ecfbb123-255c-4ba8-9ddc-e4f3126ecb51"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ee017cce-c707-477e-b962-7ad36ac8b6f6"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("65eb4909-5f5b-4196-ad15-5bc6563210f2"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b0adf53e-77a2-4eed-aaf8-7c82d8c85770"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("03cf1dc3-ee6f-4a4e-8191-5918fc0ed999"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("4dde5536-01c2-4c80-bf7f-79b5a13f4754"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("5db7908a-3545-4d98-b837-bc7a6e51bac0"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("c64a6c63-d4e0-41e6-9aa7-1f230954a1db"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("29aa5b3f-bfcc-4572-8890-01d227d0a514"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("7f7e4853-8db0-44a8-80e8-ca73bae93222"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("756ca325-1437-4ccb-8e05-7c0facd85d2d"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("04f011ce-403e-4223-b770-5f5405783f96"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("8e5cbc0d-33ce-46fe-bab5-d4e2fae2fc39"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("2524df3e-768f-4914-ac42-a5ba5760a70e"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("b4fdc335-6482-429b-962b-c37249889b79"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("143b9248-2d10-43bb-9ef8-5f73d41573df"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e936978d-d547-41c5-bf0e-256a7a303de9"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("d9516485-79c9-4729-90cc-6e7f7a723c0e"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("9a130e12-54b4-4c6d-95e4-729aa3abd8a2"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5c0da1ec-3ae1-4647-842c-d871fd6ed950"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("91a0f196-c449-4d91-81a0-29fb01e7532b"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e6a35cf9-d180-4fa3-8327-0066a4dfc504"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("55f65379-cf73-4d42-bfd3-e2a88b7fbe0c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("36d9c23b-2d10-4c1e-a800-13376a2beaa7"));

            migrationBuilder.DropColumn(
                name: "PuzzleId",
                table: "tblPuzzleStorages");

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("0fdceb90-d0ae-4235-bdbe-fd09a0b007de"), 52, 49, "49-52" },
                    { new Guid("111d95ca-94b7-40f2-8b87-d4c434710b53"), 84, 81, "81-84" },
                    { new Guid("177823ea-9a3e-4b47-b1b0-fde20986cfc4"), 100, 97, "97-100" },
                    { new Guid("1b5294e1-a03c-40b5-8f3e-cdfd7f672b1b"), 40, 37, "37-40" },
                    { new Guid("1b6cbc59-03a6-4292-b93d-cd9722d77bd6"), 68, 65, "65-68" },
                    { new Guid("299bf47c-3ff1-4cd9-8dae-303379e450d3"), 60, 57, "57-60" },
                    { new Guid("39a6dc90-aac3-49c8-969a-aa4417118366"), 4, 0, "0-4" },
                    { new Guid("450d2170-0957-4541-aa1e-9245522dde31"), 64, 61, "61-64" },
                    { new Guid("46c576f1-9d8a-4c9d-8afc-c2fe130f52d8"), 16, 13, "13-16" },
                    { new Guid("484a121c-650f-4e19-9b8a-453002407290"), 36, 33, "33-36" },
                    { new Guid("60c639f7-a07c-459c-bd9e-8c9312100192"), 24, 21, "21-24" },
                    { new Guid("61e4614a-e114-42f4-8b36-ca7b333eddda"), 32, 29, "29-32" },
                    { new Guid("64e46f37-5310-4e2f-8832-a25e4ee23326"), 12, 9, "9-12" },
                    { new Guid("69f00487-f1bd-4596-bd3d-df630cb60bcb"), 96, 93, "93-96" },
                    { new Guid("92f6882d-5b24-486d-ab92-d8ae6a7b7df2"), 28, 25, "25-28" },
                    { new Guid("9e3a24ec-155f-4b17-a4b4-269aa6cf8ca7"), 8, 5, "5-8" },
                    { new Guid("abe8138f-7645-4c73-b5fd-a0ac14b1c8fe"), 20, 17, "17-20" },
                    { new Guid("b2eee4bf-2160-4b83-9748-2548e6f474e0"), 80, 77, "77-80" },
                    { new Guid("b409239c-20a6-454f-9193-a289cfb0f723"), 72, 69, "69-72" },
                    { new Guid("b69abe8b-7bac-47da-bf34-003c0396c6d6"), 88, 85, "85-88" },
                    { new Guid("bcc056c4-e9aa-49f5-851a-b88c50674b33"), 92, 89, "89-92" },
                    { new Guid("dc6cc4a3-b812-4e9f-a222-6f755a0eeda1"), 48, 45, "45-48" },
                    { new Guid("e89ceea6-aa2c-46ec-9ad8-8f0016ad07a7"), 44, 41, "41-44" },
                    { new Guid("f24de755-27d0-4813-98b1-c204e23453ca"), 76, 73, "73-76" },
                    { new Guid("fa1b7dd1-ac7e-4103-bd4e-4368a0910dfc"), 56, 53, "53-56" }
                });

            migrationBuilder.InsertData(
                table: "tblDifficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("43f59cd4-8a5c-42f9-b2ab-1c8fe2b7b47b"), "Medium" },
                    { new Guid("5f3c7bf4-6719-4fe8-bd11-e886e0502172"), "Easy" },
                    { new Guid("802a21db-9073-438a-b1ef-b677243d6b01"), "Practice" },
                    { new Guid("f4e53544-10f5-47ac-adc0-0dfc5a73f1af"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("5113370e-9261-4b8a-accf-9268edd0bded"), "Active" },
                    { new Guid("c157f4cc-75c1-4153-bbf0-478abd9f3d67"), "Cancelled" },
                    { new Guid("daed8d61-d7a8-43e0-888d-0d106a88d0cb"), "HoldingForTournament" },
                    { new Guid("ea5d1b7b-a039-437e-8fed-bc6bed64e6bc"), "Inactive" },
                    { new Guid("fc3e2d07-5635-404c-8f49-e3c49ad947a0"), "Suspended" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("384a4f08-beac-4ad6-81e4-f291f49d73fd"), "Cancelled" },
                    { new Guid("90a8a8bf-cc51-424f-8101-a0d2d38eab96"), "Open" },
                    { new Guid("b2758f50-d298-43bf-a8aa-9733d2673907"), "Active" },
                    { new Guid("d635d2b3-fa32-4ef1-9108-f0018448ac10"), "Completed" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("0a1c96fe-8935-4d22-a88e-2e5d57c25742"), "10200-10299", 10299, 10200 },
                    { new Guid("21e9206e-7d13-49ce-a669-9d492087d03d"), "10500-10599", 10599, 10500 },
                    { new Guid("3162e4b6-d4eb-4b01-8a89-1bda1f8360f4"), "10400-10499", 10499, 10400 },
                    { new Guid("340535bf-b7ec-4676-b19b-6b11422daa5c"), "10300-10399", 10399, 10300 },
                    { new Guid("3929c3ec-9bf7-41c2-bfcf-9549f8c49e0b"), "11000-11099", 11099, 11000 },
                    { new Guid("571c91f3-d891-4eb7-97ce-f0adf66508df"), "10800-10899", 10899, 10800 },
                    { new Guid("6a290506-c1c3-47ff-a61c-c0efc76c90c4"), "10700-10799", 10799, 10700 },
                    { new Guid("6e064837-b9f7-44cf-853c-4ee871ad97d6"), "10900-10999", 10999, 10900 },
                    { new Guid("7ca0318a-b6fb-4346-a297-675dc6a3ba18"), "10100-10199", 10199, 10100 },
                    { new Guid("b8711aa7-5dc4-4ab6-9a6b-29a36cacdaa0"), "11100-11199", 11199, 11100 },
                    { new Guid("d2a612eb-9efa-4f47-beb0-176e8c384b37"), "10000-10099", 10099, 10000 },
                    { new Guid("d3403fab-4f44-4810-b340-ea34a5295952"), "10600-10699", 10699, 10600 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("2fa930dd-49a8-4099-a6b4-9b29cfe0e285"), new Guid("46c576f1-9d8a-4c9d-8afc-c2fe130f52d8"), new Guid("7ca0318a-b6fb-4346-a297-675dc6a3ba18") },
                    { new Guid("9a6425a0-f740-4b44-ab3c-86e3b88cb443"), new Guid("9e3a24ec-155f-4b17-a4b4-269aa6cf8ca7"), new Guid("d2a612eb-9efa-4f47-beb0-176e8c384b37") },
                    { new Guid("e292b32c-7ff4-4efb-bd75-268d1215aba3"), new Guid("64e46f37-5310-4e2f-8832-a25e4ee23326"), new Guid("0a1c96fe-8935-4d22-a88e-2e5d57c25742") }
                });

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("8f48990b-ec2a-4dbc-addf-6798806612c9"), new Guid("5f3c7bf4-6719-4fe8-bd11-e886e0502172") },
                    { new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), new Guid("802a21db-9073-438a-b1ef-b677243d6b01") },
                    { new Guid("d7dc79e4-a36c-49bf-b67f-d570d742ba9f"), new Guid("43f59cd4-8a5c-42f9-b2ab-1c8fe2b7b47b") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, 1 },
                    { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, 0 },
                    { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, 0 },
                    { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, 0 },
                    { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, 0 },
                    { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, 0 },
                    { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, 0 },
                    { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, 0 },
                    { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, 0 },
                    { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, 0 },
                    { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, 0 },
                    { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, 1 },
                    { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, 0 },
                    { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, 0 },
                    { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, 0 },
                    { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, 0 },
                    { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, 0 },
                    { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, 0 },
                    { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, 0 },
                    { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, 0 },
                    { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, 0 },
                    { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, 0 },
                    { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, 1 },
                    { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, 0 },
                    { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, 0 },
                    { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, 0 },
                    { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, 0 },
                    { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, 0 },
                    { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, 0 },
                    { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, 0 },
                    { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, 0 },
                    { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, 0 },
                    { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, 0 },
                    { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, 1 },
                    { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, 0 },
                    { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, 0 },
                    { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, 0 },
                    { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, 0 },
                    { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, 0 },
                    { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, 0 },
                    { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, 0 },
                    { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, 0 },
                    { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, 0 },
                    { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, 0 },
                    { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, 1 },
                    { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, 0 },
                    { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, 0 },
                    { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, 0 },
                    { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, 0 },
                    { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, 0 },
                    { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, 0 },
                    { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, 0 },
                    { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, 0 },
                    { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, 0 },
                    { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, 0 },
                    { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, 1 },
                    { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, 0 },
                    { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, 0 },
                    { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, 0 },
                    { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, 0 },
                    { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, 0 },
                    { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, 0 },
                    { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, 0 },
                    { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, 0 },
                    { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, 0 },
                    { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, 0 },
                    { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, 1 },
                    { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, 0 },
                    { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, 0 },
                    { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, 0 },
                    { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, 0 },
                    { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, 0 },
                    { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, 0 },
                    { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, 0 },
                    { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, 0 },
                    { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, 0 },
                    { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, 0 },
                    { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, 1 },
                    { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, 0 },
                    { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, 0 },
                    { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, 0 },
                    { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, 0 },
                    { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, 0 },
                    { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, 0 },
                    { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, 0 },
                    { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, 0 },
                    { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, 0 },
                    { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, 0 },
                    { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, 1 },
                    { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, 0 },
                    { 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, 0 },
                    { 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, 0 },
                    { 2, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, 0 },
                    { 3, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, 0 },
                    { 4, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, 0 },
                    { 5, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, 0 },
                    { 6, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, 0 },
                    { 7, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, 0 },
                    { 8, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, 0 },
                    { 9, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("016f75fc-30ce-432a-9f07-c02861e0fc4f"), 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, "1" },
                    { new Guid("040e0624-4d31-4e9e-87f7-7a0c3b7d063b"), 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, "1" },
                    { new Guid("1453c2ea-39ba-4a24-b80a-daa2251942f4"), 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, "1" },
                    { new Guid("18eb02c2-544c-4177-bccd-a18ed3e82e8b"), 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, "1" },
                    { new Guid("1b5876f7-3945-47d9-a2d8-620ea89d8db7"), 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, "1" },
                    { new Guid("2a526c7f-160c-471b-b553-fe4b4285bb16"), 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, "1" },
                    { new Guid("2ea178ab-cf45-4257-ba15-823f22a9343f"), 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, "1" },
                    { new Guid("2f60d589-f175-4eb1-bf2c-7ed49e26fe84"), 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 3, "1" },
                    { new Guid("3c0e62e6-2dce-4ecf-b6b9-b67fe6e07def"), 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, "1" },
                    { new Guid("4f44976e-67f9-472d-9a02-56dd2541c7b2"), 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 4, "1" },
                    { new Guid("5902a811-66cb-4a3d-8bf7-a831b9454822"), 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 9, "1" },
                    { new Guid("5b39d7e5-b1c9-47b7-b66e-c24469b1d7da"), 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 7, "1" },
                    { new Guid("5e0fd97a-9673-4dc6-8e43-6535c0f68cbf"), 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 5, "1" },
                    { new Guid("610ec034-bfed-4f42-8a97-7501c1cf4317"), 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 0, "1" },
                    { new Guid("92e8356a-5664-46eb-b56f-b1a649a58a08"), 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, "1" },
                    { new Guid("a73f4cd5-5836-4fea-9dcb-1fd5167531a1"), 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 2, "1" },
                    { new Guid("af72f976-5106-4041-9616-af002e1cd47e"), 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, "1" },
                    { new Guid("c693685f-eb07-4255-806f-06c19471b736"), 1, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 1, "1" },
                    { new Guid("fa6986f8-7eb2-4f31-8bb7-b562c65e1631"), 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 6, "1" },
                    { new Guid("fce38ee1-2e92-4407-93ee-95bc83484845"), 0, new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), 8, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("21874dc0-d5f9-4ee3-9165-1927ef1d7959"), 40, new Guid("60c639f7-a07c-459c-bd9e-8c9312100192"), new Guid("2fa930dd-49a8-4099-a6b4-9b29cfe0e285"), new DateOnly(1985, 10, 1), 120, "charlie@test.com", null, 2, null, "Charlie", 10001, new Guid("7ca0318a-b6fb-4346-a297-675dc6a3ba18"), "hashed" },
                    { new Guid("71f19065-ef2a-479e-96ff-b10be30c9d16"), 26, new Guid("92f6882d-5b24-486d-ab92-d8ae6a7b7df2"), new Guid("e292b32c-7ff4-4efb-bd75-268d1215aba3"), new DateOnly(2000, 1, 1), 150, "alpha@test.com", null, 4, null, "Alpha", 90210, new Guid("0a1c96fe-8935-4d22-a88e-2e5d57c25742"), "hashed" },
                    { new Guid("d8e85710-48f0-4821-ad7e-accf555bfb36"), 15, new Guid("46c576f1-9d8a-4c9d-8afc-c2fe130f52d8"), new Guid("9a6425a0-f740-4b44-ab3c-86e3b88cb443"), new DateOnly(2010, 5, 1), 90, "bravo@test.com", null, 1, null, "Bravo", 15000, new Guid("d2a612eb-9efa-4f47-beb0-176e8c384b37"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("4b79c92d-621f-41a2-bc37-f72c79625486"), new Guid("e292b32c-7ff4-4efb-bd75-268d1215aba3"), new DateTime(2026, 4, 7, 14, 10, 17, 328, DateTimeKind.Local).AddTicks(5877), new DateTime(2026, 4, 21, 14, 10, 17, 331, DateTimeKind.Local).AddTicks(8219), 10000000, 0m, new DateTime(2026, 4, 7, 14, 10, 17, 331, DateTimeKind.Local).AddTicks(7629), 0, new Guid("b2758f50-d298-43bf-a8aa-9733d2673907") },
                    { new Guid("8f94550a-6763-4a7e-9a7f-30d905d33dd7"), new Guid("9a6425a0-f740-4b44-ab3c-86e3b88cb443"), new DateTime(2026, 4, 7, 14, 10, 17, 331, DateTimeKind.Local).AddTicks(9563), new DateTime(2026, 4, 21, 14, 10, 17, 331, DateTimeKind.Local).AddTicks(9566), 10, 70m, new DateTime(2026, 4, 7, 14, 10, 17, 331, DateTimeKind.Local).AddTicks(9565), 0, new Guid("b2758f50-d298-43bf-a8aa-9733d2673907") },
                    { new Guid("dbceb18e-1521-4555-ad57-00c6b35d36f8"), new Guid("9a6425a0-f740-4b44-ab3c-86e3b88cb443"), new DateTime(2026, 4, 7, 14, 10, 17, 331, DateTimeKind.Local).AddTicks(9545), new DateTime(2026, 4, 21, 14, 10, 17, 331, DateTimeKind.Local).AddTicks(9558), 10, 70m, new DateTime(2026, 4, 7, 14, 10, 17, 331, DateTimeKind.Local).AddTicks(9556), 0, new Guid("b2758f50-d298-43bf-a8aa-9733d2673907") }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("1bc666fd-8320-453b-9aa2-fd59a1b6908f"), 5m, 3, new Guid("4b79c92d-621f-41a2-bc37-f72c79625486") },
                    { new Guid("6b249dd3-22bc-4545-9595-47b976dde7c8"), 10m, 2, new Guid("4b79c92d-621f-41a2-bc37-f72c79625486") },
                    { new Guid("6babbe98-b841-4fde-a5ad-54cb7122295c"), 45m, 1, new Guid("4b79c92d-621f-41a2-bc37-f72c79625486") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "PlayerId", "PuzzleId" },
                values: new object[] { new Guid("2524df3e-768f-4914-ac42-a5ba5760a70e"), new Guid("9a130e12-54b4-4c6d-95e4-729aa3abd8a2"), new Guid("c64a6c63-d4e0-41e6-9aa7-1f230954a1db") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("63ca8b1e-9a3b-4b29-bac2-3c8b21c6e816"), true, new DateTime(2026, 4, 7, 19, 10, 17, 378, DateTimeKind.Utc).AddTicks(2498), null, null, new Guid("71f19065-ef2a-479e-96ff-b10be30c9d16"), new DateTime(2026, 3, 7, 14, 10, 17, 378, DateTimeKind.Local).AddTicks(3723), new Guid("5113370e-9261-4b8a-accf-9268edd0bded") });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("0616a1ea-47f5-4be7-a417-0f2547be76f8"), 100.0, new DateTime(2026, 4, 7, 14, 10, 17, 375, DateTimeKind.Local).AddTicks(4492), 500.0, 20.0, new Guid("71f19065-ef2a-479e-96ff-b10be30c9d16") },
                    { new Guid("be2c5636-3c96-4f7b-8b5d-e605cf56445b"), 50.0, new DateTime(2026, 4, 7, 14, 10, 17, 375, DateTimeKind.Local).AddTicks(5073), 200.0, 10.0, new Guid("d8e85710-48f0-4821-ad7e-accf555bfb36") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("2c471829-cd1c-4880-b123-cfd4116a978f"), new Guid("c2a95dac-3c58-4e79-a591-bb466151b03d"), false, 0, 10, new Guid("3fab89aa-1c55-45f1-adac-012b1dbef896") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("a49d747a-c09c-4c79-918d-311e2c0dc71d"), false, new DateTime(2026, 4, 7, 14, 10, 17, 401, DateTimeKind.Local).AddTicks(5684), new Guid("71f19065-ef2a-479e-96ff-b10be30c9d16"), new Guid("2c471829-cd1c-4880-b123-cfd4116a978f"), new DateTime(2026, 4, 7, 14, 5, 17, 401, DateTimeKind.Local).AddTicks(5097) });
        }
    }
}
