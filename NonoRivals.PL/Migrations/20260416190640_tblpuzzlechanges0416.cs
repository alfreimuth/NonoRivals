using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class tblpuzzlechanges0416 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblPuzzles_tblPuzzleStorages_PuzzleStorageId",
                table: "tblPuzzles");

            migrationBuilder.DropIndex(
                name: "IX_tblPuzzles_PuzzleStorageId",
                table: "tblPuzzles");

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

            migrationBuilder.AddColumn<Guid>(
                name: "PlayerId",
                table: "tblPuzzles",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("002f784a-6112-4203-b078-edeea64e997b"), 36, 33, "33-36" },
                    { new Guid("0e28ae43-7f8a-4cad-b85f-8637671cded5"), 76, 73, "73-76" },
                    { new Guid("1829a698-4dc1-4986-a1fb-f26bccaa4878"), 64, 61, "61-64" },
                    { new Guid("1a5ff4fe-6f8e-4f2c-a62a-4d9fe9862896"), 88, 85, "85-88" },
                    { new Guid("2087d39d-933e-45f9-8c0d-fa7353aacc1b"), 52, 49, "49-52" },
                    { new Guid("27588147-2070-4a1f-a312-79966d3ae871"), 84, 81, "81-84" },
                    { new Guid("2ba50489-2019-4862-8be0-910aaa0704a0"), 72, 69, "69-72" },
                    { new Guid("42055906-1fad-42b3-b27a-e7cdf7a3571b"), 80, 77, "77-80" },
                    { new Guid("447f2e2f-7735-44af-9985-d8c06b29e0fd"), 100, 97, "97-100" },
                    { new Guid("4f1b7aaa-f55a-4db0-aba2-cad7bee2d940"), 92, 89, "89-92" },
                    { new Guid("5f106885-de70-4362-a3ee-b70adc318e4d"), 12, 9, "9-12" },
                    { new Guid("6c75d81e-7d72-486a-af97-2601d81967bc"), 56, 53, "53-56" },
                    { new Guid("739d49b8-4888-47d0-8c5e-0c2539dfe50b"), 48, 45, "45-48" },
                    { new Guid("7f3fbec6-8c93-4204-a5e8-12ab9c96efef"), 20, 17, "17-20" },
                    { new Guid("86d58cec-0f47-4439-83b8-2529c95ccf6d"), 24, 21, "21-24" },
                    { new Guid("8e107bbf-068a-4642-975c-d60a8056d000"), 28, 25, "25-28" },
                    { new Guid("952e2572-e531-4699-9b63-71798ffabcb8"), 8, 5, "5-8" },
                    { new Guid("9d0aa3d0-3622-495c-97f4-d5100353955d"), 60, 57, "57-60" },
                    { new Guid("a369ef79-0d31-4f41-b13b-b7cf791eb1ff"), 44, 41, "41-44" },
                    { new Guid("ac9609f3-8f22-41f9-9b34-2ea3bafdc0d7"), 96, 93, "93-96" },
                    { new Guid("c43ff88e-af4c-4526-be78-ed36f2b02039"), 40, 37, "37-40" },
                    { new Guid("c92ca62d-d21b-483b-a4fa-b5e616e582d8"), 32, 29, "29-32" },
                    { new Guid("d359e8b8-6d5a-425c-9b81-99933d0a3af6"), 68, 65, "65-68" },
                    { new Guid("dec27012-d021-430d-a798-59eee3c9dd85"), 4, 0, "0-4" },
                    { new Guid("fc15726e-cc92-48f0-b153-c8cae0e51cc6"), 16, 13, "13-16" }
                });

            migrationBuilder.InsertData(
                table: "tblDifficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("33ebf998-d3ae-4140-8a64-220d156f054b"), "Easy" },
                    { new Guid("34f31689-b7ef-433c-9c6d-87943a5b8d9f"), "Practice" },
                    { new Guid("3b131217-a942-4a14-a8f9-b94e2ae4299b"), "Medium" },
                    { new Guid("c4ea2730-cbf4-4c6c-961b-a2d026448774"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("4274aa4f-847b-480c-8242-9173bc39761f"), "Inactive" },
                    { new Guid("4a679e05-b09a-4c2f-af94-5d34be2d7f00"), "Active" },
                    { new Guid("e7ecc103-6be2-462c-8984-de19baf66851"), "Suspended" },
                    { new Guid("ea98bf1b-c704-4432-a946-7e5452a443a8"), "HoldingForTournament" },
                    { new Guid("ffe2dbb6-f37e-4ca4-ac32-8b44aba26bce"), "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("2dc5dd4b-3490-412c-a42c-8db1db27c386"), "Active" },
                    { new Guid("516b5a65-bfe3-44fd-bbf1-c83efd626dca"), "Cancelled" },
                    { new Guid("8eefe60c-5e87-4a4d-9764-3e5cbac4df60"), "Open" },
                    { new Guid("f6915947-11cb-4386-964d-fcd0da212c42"), "Completed" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("10d4d9af-96f8-46f1-96b2-9dd46a0d06ee"), "10600-10699", 10699, 10600 },
                    { new Guid("2997a1d0-d278-4e6e-974f-6951543d714c"), "10000-10099", 10099, 10000 },
                    { new Guid("54c616e0-4eb5-49c8-bbde-1f09202dee64"), "11000-11099", 11099, 11000 },
                    { new Guid("8bbf5f7c-64e5-4170-9f8e-d8a6ea2ae10c"), "11100-11199", 11199, 11100 },
                    { new Guid("938d0fb8-7646-469f-b093-335d8352dc11"), "10200-10299", 10299, 10200 },
                    { new Guid("a231e9b2-9e15-46ef-8162-b821d3992dba"), "10700-10799", 10799, 10700 },
                    { new Guid("a53184b4-5490-49c8-9918-38836810e4c9"), "10500-10599", 10599, 10500 },
                    { new Guid("bf7a6d24-a8e0-453d-837c-a6f0300f54bc"), "10300-10399", 10399, 10300 },
                    { new Guid("c20ec1e7-2e0d-4f75-82f5-6d00e9d61965"), "10400-10499", 10499, 10400 },
                    { new Guid("c268eb33-8430-42e2-add0-b61a12395f8a"), "10100-10199", 10199, 10100 },
                    { new Guid("df717d84-b73a-4353-8308-2c0cef2aa300"), "10900-10999", 10999, 10900 },
                    { new Guid("e95ed09d-87e1-4bb6-9159-3318550322ca"), "10800-10899", 10899, 10800 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("a6c35c8d-3274-460a-b94c-e8040689d9f9"), new Guid("fc15726e-cc92-48f0-b153-c8cae0e51cc6"), new Guid("c268eb33-8430-42e2-add0-b61a12395f8a") },
                    { new Guid("bb858c78-da77-45e9-bc56-e6d315dcce55"), new Guid("5f106885-de70-4362-a3ee-b70adc318e4d"), new Guid("938d0fb8-7646-469f-b093-335d8352dc11") },
                    { new Guid("f4142e11-e285-40ed-af71-32ee8b17de6a"), new Guid("952e2572-e531-4699-9b63-71798ffabcb8"), new Guid("2997a1d0-d278-4e6e-974f-6951543d714c") }
                });

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("2948017f-d435-49f9-93f4-c3b4a68b8dba"), new Guid("33ebf998-d3ae-4140-8a64-220d156f054b") },
                    { new Guid("42e8f730-6f7e-49a2-b4ed-314588039933"), new Guid("3b131217-a942-4a14-a8f9-b94e2ae4299b") },
                    { new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), new Guid("34f31689-b7ef-433c-9c6d-87943a5b8d9f") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, 1 },
                    { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, 0 },
                    { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, 0 },
                    { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, 0 },
                    { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, 0 },
                    { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, 0 },
                    { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, 0 },
                    { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, 0 },
                    { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, 0 },
                    { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, 0 },
                    { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, 0 },
                    { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, 1 },
                    { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, 0 },
                    { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, 0 },
                    { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, 0 },
                    { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, 0 },
                    { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, 0 },
                    { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, 0 },
                    { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, 0 },
                    { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, 0 },
                    { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, 0 },
                    { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, 0 },
                    { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, 1 },
                    { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, 0 },
                    { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, 0 },
                    { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, 0 },
                    { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, 0 },
                    { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, 0 },
                    { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, 0 },
                    { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, 0 },
                    { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, 0 },
                    { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, 0 },
                    { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, 0 },
                    { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, 1 },
                    { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, 0 },
                    { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, 0 },
                    { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, 0 },
                    { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, 0 },
                    { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, 0 },
                    { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, 0 },
                    { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, 0 },
                    { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, 0 },
                    { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, 0 },
                    { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, 0 },
                    { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, 1 },
                    { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, 0 },
                    { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, 0 },
                    { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, 0 },
                    { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, 0 },
                    { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, 0 },
                    { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, 0 },
                    { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, 0 },
                    { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, 0 },
                    { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, 0 },
                    { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, 0 },
                    { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, 1 },
                    { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, 0 },
                    { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, 0 },
                    { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, 0 },
                    { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, 0 },
                    { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, 0 },
                    { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, 0 },
                    { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, 0 },
                    { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, 0 },
                    { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, 0 },
                    { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, 0 },
                    { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, 1 },
                    { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, 0 },
                    { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, 0 },
                    { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, 0 },
                    { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, 0 },
                    { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, 0 },
                    { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, 0 },
                    { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, 0 },
                    { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, 0 },
                    { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, 0 },
                    { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, 0 },
                    { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, 1 },
                    { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, 0 },
                    { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, 0 },
                    { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, 0 },
                    { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, 0 },
                    { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, 0 },
                    { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, 0 },
                    { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, 0 },
                    { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, 0 },
                    { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, 0 },
                    { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, 0 },
                    { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, 1 },
                    { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, 0 },
                    { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, 0 },
                    { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, 0 },
                    { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, 0 },
                    { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, 0 },
                    { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, 0 },
                    { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, 0 },
                    { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, 0 },
                    { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, 0 },
                    { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, 0 },
                    { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("12cb35d2-e175-4c57-8df2-e8edd6d66c90"), 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, "1" },
                    { new Guid("27bc5132-638a-4deb-99bb-9697b1010cc8"), 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, "1" },
                    { new Guid("2811ca37-e46d-46c1-b066-198d7145593c"), 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, "1" },
                    { new Guid("293335a1-abda-4c71-a01a-67557a003190"), 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, "1" },
                    { new Guid("302ec335-e772-416d-b14a-b7deb5fe094c"), 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7, "1" },
                    { new Guid("4df1e24b-ec61-4641-9625-4f44b1acff35"), 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, "1" },
                    { new Guid("52bc5159-cbc8-4fe2-ae16-57a5aa6ca34a"), 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, "1" },
                    { new Guid("551cf4cb-c0fd-4025-a648-c26d1cf93f57"), 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, "1" },
                    { new Guid("625e7913-38c8-430e-9053-0ecf02b7bf70"), 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, "1" },
                    { new Guid("66e5c663-7e33-4bc7-9488-a002014a4258"), 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, "1" },
                    { new Guid("7c566f63-cf93-451b-b72f-8ae1404de9dc"), 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3, "1" },
                    { new Guid("7de54843-de49-415f-86b4-9b988f5d8ed6"), 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1, "1" },
                    { new Guid("8c774d74-b3f8-485f-9aa6-6aaaf079e091"), 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0, "1" },
                    { new Guid("b5200c66-d56f-4dec-84c1-295c87e2c0e1"), 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6, "1" },
                    { new Guid("c6968c14-cc4f-44ee-bc96-5a09e908a6ef"), 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5, "1" },
                    { new Guid("d2ff0414-c31b-4476-8078-834a3ac87da9"), 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9, "1" },
                    { new Guid("da4becf9-18e2-4d24-af46-d3ea22a3d636"), 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, "1" },
                    { new Guid("dcdb3054-b7d1-440e-b2df-1e4dbe97dbab"), 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2, "1" },
                    { new Guid("ea130982-234c-4ae7-baaa-af84f28c9b51"), 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8, "1" },
                    { new Guid("f26a2153-dacc-46b7-bb3d-0904145c251a"), 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("3c61960c-8758-4a8b-9f54-6284f4408a21"), 40, new Guid("86d58cec-0f47-4439-83b8-2529c95ccf6d"), new Guid("a6c35c8d-3274-460a-b94c-e8040689d9f9"), new DateOnly(1985, 10, 1), 120, "charlie@test.com", null, 2, null, "Charlie", 10001, new Guid("c268eb33-8430-42e2-add0-b61a12395f8a"), "hashed" },
                    { new Guid("b5c719ab-859d-4132-b453-af2719daa579"), 26, new Guid("8e107bbf-068a-4642-975c-d60a8056d000"), new Guid("bb858c78-da77-45e9-bc56-e6d315dcce55"), new DateOnly(2000, 1, 1), 150, "alpha@test.com", null, 4, null, "Alpha", 90210, new Guid("938d0fb8-7646-469f-b093-335d8352dc11"), "YxhVOJnarilBcYwCUIru6TivGhw=" },
                    { new Guid("f54d512c-7605-48fa-a714-ae6531890594"), 15, new Guid("fc15726e-cc92-48f0-b153-c8cae0e51cc6"), new Guid("f4142e11-e285-40ed-af71-32ee8b17de6a"), new DateOnly(2010, 5, 1), 90, "bravo@test.com", null, 1, null, "Bravo", 15000, new Guid("2997a1d0-d278-4e6e-974f-6951543d714c"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "GridId", "IsChecked", "PlayerId", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("78a51bab-65d4-4483-a49b-d7d8de8b3be0"), new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), false, new Guid("00000000-0000-0000-0000-000000000000"), 0, 10, new Guid("d9208e11-242c-47af-8cd3-c579fd59e4d9") });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("2cbac063-0e4c-42ca-a68f-3f445d6b78ca"), new Guid("bb858c78-da77-45e9-bc56-e6d315dcce55"), new DateTime(2026, 4, 16, 14, 6, 38, 826, DateTimeKind.Local).AddTicks(7854), new DateTime(2026, 4, 30, 14, 6, 38, 830, DateTimeKind.Local).AddTicks(96), 10000000, 0m, new DateTime(2026, 4, 16, 14, 6, 38, 829, DateTimeKind.Local).AddTicks(9511), 0, new Guid("2dc5dd4b-3490-412c-a42c-8db1db27c386") },
                    { new Guid("88aa4cce-4328-4bd4-a722-630d07512050"), new Guid("f4142e11-e285-40ed-af71-32ee8b17de6a"), new DateTime(2026, 4, 16, 14, 6, 38, 830, DateTimeKind.Local).AddTicks(1487), new DateTime(2026, 4, 30, 14, 6, 38, 830, DateTimeKind.Local).AddTicks(1490), 10, 70m, new DateTime(2026, 4, 16, 14, 6, 38, 830, DateTimeKind.Local).AddTicks(1489), 0, new Guid("2dc5dd4b-3490-412c-a42c-8db1db27c386") },
                    { new Guid("e04a35b4-bb85-4e78-a0bb-f4198cac40b8"), new Guid("f4142e11-e285-40ed-af71-32ee8b17de6a"), new DateTime(2026, 4, 16, 14, 6, 38, 830, DateTimeKind.Local).AddTicks(1469), new DateTime(2026, 4, 30, 14, 6, 38, 830, DateTimeKind.Local).AddTicks(1482), 10, 70m, new DateTime(2026, 4, 16, 14, 6, 38, 830, DateTimeKind.Local).AddTicks(1480), 0, new Guid("2dc5dd4b-3490-412c-a42c-8db1db27c386") }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("0d213d13-9869-4e2b-a715-2fa333165f48"), 5m, 3, new Guid("2cbac063-0e4c-42ca-a68f-3f445d6b78ca") },
                    { new Guid("1cb3b708-7b40-4c65-a27d-291004439a73"), 45m, 1, new Guid("2cbac063-0e4c-42ca-a68f-3f445d6b78ca") },
                    { new Guid("86b7008f-5fc3-4d35-bb74-64a4c0fdfc04"), 10m, 2, new Guid("2cbac063-0e4c-42ca-a68f-3f445d6b78ca") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "PlayerId", "PuzzleId" },
                values: new object[] { new Guid("d9208e11-242c-47af-8cd3-c579fd59e4d9"), new Guid("b5c719ab-859d-4132-b453-af2719daa579"), new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("909c761a-f6b7-4ca2-afd6-223b3a634792"), true, new DateTime(2026, 4, 16, 19, 6, 38, 883, DateTimeKind.Utc).AddTicks(575), null, null, new Guid("b5c719ab-859d-4132-b453-af2719daa579"), new DateTime(2026, 3, 16, 14, 6, 38, 883, DateTimeKind.Local).AddTicks(1699), new Guid("4a679e05-b09a-4c2f-af94-5d34be2d7f00") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("01449f02-a845-4ba9-be87-5c76e2ddf881"), false, new DateTime(2026, 4, 16, 14, 6, 38, 909, DateTimeKind.Local).AddTicks(8814), new Guid("b5c719ab-859d-4132-b453-af2719daa579"), new Guid("78a51bab-65d4-4483-a49b-d7d8de8b3be0"), new DateTime(2026, 4, 16, 14, 1, 38, 909, DateTimeKind.Local).AddTicks(8218) });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("9ae1479c-90b0-43d0-b394-ed777d88a20b"), 50.0, new DateTime(2026, 4, 16, 14, 6, 38, 880, DateTimeKind.Local).AddTicks(2326), 200.0, 10.0, new Guid("f54d512c-7605-48fa-a714-ae6531890594") },
                    { new Guid("a62a67b5-7225-4026-a9f0-053147f4949b"), 100.0, new DateTime(2026, 4, 16, 14, 6, 38, 880, DateTimeKind.Local).AddTicks(1702), 500.0, 20.0, new Guid("b5c719ab-859d-4132-b453-af2719daa579") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzleStorages_PuzzleId",
                table: "tblPuzzleStorages",
                column: "PuzzleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzles_PlayerId",
                table: "tblPuzzles",
                column: "PlayerId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblPuzzles_tblPlayers_PlayerId",
                table: "tblPuzzles",
                column: "PlayerId",
                principalTable: "tblPlayers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblPuzzleStorages_tblPuzzles_PuzzleId",
                table: "tblPuzzleStorages",
                column: "PuzzleId",
                principalTable: "tblPuzzles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblPuzzles_tblPlayers_PlayerId",
                table: "tblPuzzles");

            migrationBuilder.DropForeignKey(
                name: "FK_tblPuzzleStorages_tblPuzzles_PuzzleId",
                table: "tblPuzzleStorages");

            migrationBuilder.DropIndex(
                name: "IX_tblPuzzleStorages_PuzzleId",
                table: "tblPuzzleStorages");

            migrationBuilder.DropIndex(
                name: "IX_tblPuzzles_PlayerId",
                table: "tblPuzzles");

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("002f784a-6112-4203-b078-edeea64e997b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0e28ae43-7f8a-4cad-b85f-8637671cded5"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1829a698-4dc1-4986-a1fb-f26bccaa4878"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1a5ff4fe-6f8e-4f2c-a62a-4d9fe9862896"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2087d39d-933e-45f9-8c0d-fa7353aacc1b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("27588147-2070-4a1f-a312-79966d3ae871"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2ba50489-2019-4862-8be0-910aaa0704a0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("42055906-1fad-42b3-b27a-e7cdf7a3571b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("447f2e2f-7735-44af-9985-d8c06b29e0fd"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4f1b7aaa-f55a-4db0-aba2-cad7bee2d940"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6c75d81e-7d72-486a-af97-2601d81967bc"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("739d49b8-4888-47d0-8c5e-0c2539dfe50b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7f3fbec6-8c93-4204-a5e8-12ab9c96efef"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9d0aa3d0-3622-495c-97f4-d5100353955d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a369ef79-0d31-4f41-b13b-b7cf791eb1ff"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ac9609f3-8f22-41f9-9b34-2ea3bafdc0d7"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c43ff88e-af4c-4526-be78-ed36f2b02039"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c92ca62d-d21b-483b-a4fa-b5e616e582d8"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d359e8b8-6d5a-425c-9b81-99933d0a3af6"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("dec27012-d021-430d-a798-59eee3c9dd85"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("12cb35d2-e175-4c57-8df2-e8edd6d66c90"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("27bc5132-638a-4deb-99bb-9697b1010cc8"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2811ca37-e46d-46c1-b066-198d7145593c"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("293335a1-abda-4c71-a01a-67557a003190"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("302ec335-e772-416d-b14a-b7deb5fe094c"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("4df1e24b-ec61-4641-9625-4f44b1acff35"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("52bc5159-cbc8-4fe2-ae16-57a5aa6ca34a"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("551cf4cb-c0fd-4025-a648-c26d1cf93f57"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("625e7913-38c8-430e-9053-0ecf02b7bf70"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("66e5c663-7e33-4bc7-9488-a002014a4258"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("7c566f63-cf93-451b-b72f-8ae1404de9dc"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("7de54843-de49-415f-86b4-9b988f5d8ed6"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8c774d74-b3f8-485f-9aa6-6aaaf079e091"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("b5200c66-d56f-4dec-84c1-295c87e2c0e1"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("c6968c14-cc4f-44ee-bc96-5a09e908a6ef"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d2ff0414-c31b-4476-8078-834a3ac87da9"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("da4becf9-18e2-4d24-af46-d3ea22a3d636"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("dcdb3054-b7d1-440e-b2df-1e4dbe97dbab"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("ea130982-234c-4ae7-baaa-af84f28c9b51"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("f26a2153-dacc-46b7-bb3d-0904145c251a"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("c4ea2730-cbf4-4c6c-961b-a2d026448774"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("2948017f-d435-49f9-93f4-c3b4a68b8dba"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("42e8f730-6f7e-49a2-b4ed-314588039933"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("3c61960c-8758-4a8b-9f54-6284f4408a21"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("0d213d13-9869-4e2b-a715-2fa333165f48"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("1cb3b708-7b40-4c65-a27d-291004439a73"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("86b7008f-5fc3-4d35-bb74-64a4c0fdfc04"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("d9208e11-242c-47af-8cd3-c579fd59e4d9"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("4274aa4f-847b-480c-8242-9173bc39761f"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("e7ecc103-6be2-462c-8984-de19baf66851"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("ea98bf1b-c704-4432-a946-7e5452a443a8"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("ffe2dbb6-f37e-4ca4-ac32-8b44aba26bce"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("909c761a-f6b7-4ca2-afd6-223b3a634792"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("01449f02-a845-4ba9-be87-5c76e2ddf881"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("516b5a65-bfe3-44fd-bbf1-c83efd626dca"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("8eefe60c-5e87-4a4d-9764-3e5cbac4df60"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("f6915947-11cb-4386-964d-fcd0da212c42"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("88aa4cce-4328-4bd4-a722-630d07512050"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("e04a35b4-bb85-4e78-a0bb-f4198cac40b8"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("9ae1479c-90b0-43d0-b394-ed777d88a20b"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("a62a67b5-7225-4026-a9f0-053147f4949b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("10d4d9af-96f8-46f1-96b2-9dd46a0d06ee"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("54c616e0-4eb5-49c8-bbde-1f09202dee64"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8bbf5f7c-64e5-4170-9f8e-d8a6ea2ae10c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a231e9b2-9e15-46ef-8162-b821d3992dba"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a53184b4-5490-49c8-9918-38836810e4c9"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bf7a6d24-a8e0-453d-837c-a6f0300f54bc"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c20ec1e7-2e0d-4f75-82f5-6d00e9d61965"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("df717d84-b73a-4353-8308-2c0cef2aa300"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e95ed09d-87e1-4bb6-9159-3318550322ca"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("86d58cec-0f47-4439-83b8-2529c95ccf6d"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a6c35c8d-3274-460a-b94c-e8040689d9f9"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("33ebf998-d3ae-4140-8a64-220d156f054b"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("3b131217-a942-4a14-a8f9-b94e2ae4299b"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("b5c719ab-859d-4132-b453-af2719daa579"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("f54d512c-7605-48fa-a714-ae6531890594"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("78a51bab-65d4-4483-a49b-d7d8de8b3be0"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("4a679e05-b09a-4c2f-af94-5d34be2d7f00"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("2cbac063-0e4c-42ca-a68f-3f445d6b78ca"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8e107bbf-068a-4642-975c-d60a8056d000"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("fc15726e-cc92-48f0-b153-c8cae0e51cc6"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bb858c78-da77-45e9-bc56-e6d315dcce55"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f4142e11-e285-40ed-af71-32ee8b17de6a"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("986dae8c-8e4d-4907-ac31-94f449fa42d9"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("2dc5dd4b-3490-412c-a42c-8db1db27c386"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c268eb33-8430-42e2-add0-b61a12395f8a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5f106885-de70-4362-a3ee-b70adc318e4d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("952e2572-e531-4699-9b63-71798ffabcb8"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("34f31689-b7ef-433c-9c6d-87943a5b8d9f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2997a1d0-d278-4e6e-974f-6951543d714c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("938d0fb8-7646-469f-b093-335d8352dc11"));

            migrationBuilder.DropColumn(
                name: "PlayerId",
                table: "tblPuzzles");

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
                    { new Guid("195277d9-dc03-4524-9582-5a304a125a02"), 40, new Guid("65eb4909-5f5b-4196-ad15-5bc6563210f2"), new Guid("b0adf53e-77a2-4eed-aaf8-7c82d8c85770"), new DateOnly(1985, 10, 1), 120, "charlie@test.com", null, 2, null, "Charlie", 10001, new Guid("143b9248-2d10-43bb-9ef8-5f73d41573df"), "hashed" },
                    { new Guid("5db7908a-3545-4d98-b837-bc7a6e51bac0"), 15, new Guid("756ca325-1437-4ccb-8e05-7c0facd85d2d"), new Guid("04f011ce-403e-4223-b770-5f5405783f96"), new DateOnly(2010, 5, 1), 90, "bravo@test.com", null, 1, null, "Bravo", 15000, new Guid("5c0da1ec-3ae1-4647-842c-d871fd6ed950"), "hashed" },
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
                values: new object[] { new Guid("2524df3e-768f-4914-ac42-a5ba5760a70e"), new Guid("9a130e12-54b4-4c6d-95e4-729aa3abd8a2"), new Guid("00000000-0000-0000-0000-000000000000") });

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

            migrationBuilder.CreateIndex(
                name: "IX_tblPuzzles_PuzzleStorageId",
                table: "tblPuzzles",
                column: "PuzzleStorageId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblPuzzles_tblPuzzleStorages_PuzzleStorageId",
                table: "tblPuzzles",
                column: "PuzzleStorageId",
                principalTable: "tblPuzzleStorages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
