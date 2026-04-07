using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class playerdb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2df8747c-0b71-4656-909d-cc402625a352"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2f75ef5e-cac2-4807-ad57-ab4faf2ce80e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("40f52a6f-a61d-4377-94a7-f72e80f0037a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("448679be-1e72-4746-abf7-cea723d4cdb7"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("61b4a0aa-ac0f-428e-81a9-c5e9edaa890f"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("64ac7a4a-2665-4ade-b0a1-4867319c31f0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7191ee17-31ad-4a3d-9ce7-017d5257ad7a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7369b482-574f-4288-a786-8bc3477053bc"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("86ccefe5-9129-4adf-b518-bc709edd68e2"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8baca60b-3c28-414e-b2c2-bf62ac0d33c1"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a41586e6-0e69-49b3-910d-2084dcf6e964"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a66670e9-72d5-4466-8da0-c215a5ed38c9"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c0ec7e1b-1752-4d66-9d20-7f0925888459"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c2591e64-bb34-4085-a5c8-682d9a8fe842"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("cd99b77c-7ea8-4add-9f5a-8c31b6bfc29d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("dc1353c5-7d46-4a75-a3ae-14e2acc65498"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e311f60e-eb6f-4a06-aed4-ac23a13db72d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("eb49cae1-bab3-4390-b30d-d7746d60c280"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f717ac0f-e4c8-4ef9-ba8a-cf476d8bce15"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f9bfb8a8-7707-460b-b73d-0fc9699b4307"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("0a8d62f9-c1f8-4166-8a43-88acd0e2749f"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("1a0587b7-d3dc-4d99-81cc-e4982cbf7094"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2b143592-dd96-4dc6-b587-b536784e9830"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2e2325f1-dad5-4cac-b42c-dff83633c313"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("32aa478b-4229-44a0-b3ea-381089dfceac"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("35c73e33-76c7-4b1e-95a8-6e6787f03297"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5264be52-9896-4a02-8bee-7eab1484d850"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("56d172d3-6e4c-4ba4-8a5b-b719d85b5998"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("67eacfeb-bd69-49f9-8fc8-5f0587be4d7c"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6aa09e84-7cae-4008-95b6-5dfebc46a7f2"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("73990605-7541-49f2-be16-612d2dad8e5b"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8d4e5c04-e419-414b-ad60-38ab3c02524a"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("90d28b74-5058-4fa6-8b1b-f40c3621253e"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("b066d8a4-36b6-4047-beb2-cfff51dd0b72"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("cd70de9a-5080-43ae-8a57-61af7383a61f"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d222866e-8db1-4a81-8e1d-b0b872f58155"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d537b1c1-1537-4adc-8239-0344c1e627e4"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e649db7b-4b62-412e-9b43-ba306529ab60"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("ef5fe752-1ecc-409c-bc40-e08bf6ed7cba"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("f1afc527-547d-4380-a1be-2678dfcde392"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("e7549833-df83-43cd-9593-39a3c9c58d29"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("0654eb58-5682-4fe6-a0a4-ccce49e45d6c"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("ba741812-f8cb-42b7-a23f-644199be362c"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("17255d1f-9334-4547-80a7-0f69896b3594"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("a4cd539c-0881-4313-9337-e0042f8db157"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("a9c17e79-01b3-4098-8588-db91d1cc6dc2"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("e2d6fa89-5a70-4ed9-b81b-101ca3a4941f"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("035e1a88-281a-49fb-a960-36f0074986b8"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("8d9fadff-d410-48ce-80d1-655b0ef086fd"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("92dd175f-cd60-47d3-b9d1-49037105eddd"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("d3e1cbd9-fcd4-4588-b93e-62f322930207"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("e355d896-7cee-4fd7-87dc-21ebf70e25ba"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("d201e885-3eab-442e-bdc9-fe88c4986972"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("08c0c22f-9368-4188-b702-5bdb6a2754f6"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("2db49eac-0362-453b-af73-3a7517eed17d"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("7866a3d3-57ff-4b2f-aaec-6953aebe45b3"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("c6ff04c5-e5d2-4183-903e-818c90979896"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("d3b46c29-5671-495d-b838-a88140fcd824"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("6db5cc3f-92d2-4393-864e-f241a155a990"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("f00f4b63-07d8-4fb5-b9f5-772395e9b08a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1d98ad3f-7aaa-412f-a089-e54839cb14e6"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5f49b69c-6978-4f7c-b857-49ff4419726c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("61186c55-8f8e-40e0-8509-a4d0251cf082"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8232fe28-d95c-4512-a34a-e310c603cca2"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("89300828-122c-4fcf-af57-1798e82871ec"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("93fa4c5a-08c9-4d07-a88b-3baeaa0a8e19"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a67926c7-daef-4dff-91b0-21c99ec14725"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b50114d7-e9ff-489f-9044-d452b5889f96"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f22eb21f-c459-4959-8569-f12ec66dc1ad"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("320f9d71-58e3-4070-93bc-db9e99efa1fd"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a358654e-744f-48cf-8d09-8f151747affb"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("4b7373e1-5db3-41a8-93cd-5c10d1f17559"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("5e06385e-6837-42f1-8667-edd32ccf581e"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("adb31776-f007-4c6b-a8b6-59a8de884bd9"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("c3296465-1a31-40cf-9880-c10a74c610cd"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("07ebb70a-6a64-4c19-bb1e-929a561c3b6c"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("69fe6218-70ce-446e-a1f0-609074f04646"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bd347f48-8e80-4d39-8f5c-e2e83d8e413c"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("53e1deb2-fb5b-4562-ade7-a67efcf15d1d"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("e55904fe-4027-4263-b641-619491162592"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("16f70184-687e-4900-8144-1a05d3447abc"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("1dcfcb9c-ffde-4adc-8f7e-de66ff9814b4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b632b8e1-432d-4399-af64-bb334ddcbc4d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("58e73b55-1a05-4a91-aa1f-2388a54cdb65"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("85a2266f-7cd3-4335-add8-f4f44cb80006"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("dc4c707e-963d-4897-9c55-ae499dd492d5"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("49041f92-72f0-4ec2-aa63-fc345d91a3f2"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5ba6cc09-2b4b-4256-ba39-ead090d6b063"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("43ebfa2f-b8f4-4c6e-aad0-5a9878109582"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2705a23a-fece-48f2-bd15-503334838eb1"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8b11595f-366f-42ed-93d3-8d54474d3747"));

            migrationBuilder.AlterColumn<Guid>(
                name: "ZipBracketId",
                table: "tblPlayers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "AgeBracketId",
                table: "tblPlayers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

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
                columns: new[] { "Id", "PlayerId" },
                values: new object[] { new Guid("3fab89aa-1c55-45f1-adac-012b1dbef896"), new Guid("71f19065-ef2a-479e-96ff-b10be30c9d16") });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<Guid>(
                name: "ZipBracketId",
                table: "tblPlayers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "AgeBracketId",
                table: "tblPlayers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("2705a23a-fece-48f2-bd15-503334838eb1"), 12, 9, "9-12" },
                    { new Guid("2df8747c-0b71-4656-909d-cc402625a352"), 64, 61, "61-64" },
                    { new Guid("2f75ef5e-cac2-4807-ad57-ab4faf2ce80e"), 60, 57, "57-60" },
                    { new Guid("320f9d71-58e3-4070-93bc-db9e99efa1fd"), 24, 21, "21-24" },
                    { new Guid("40f52a6f-a61d-4377-94a7-f72e80f0037a"), 72, 69, "69-72" },
                    { new Guid("448679be-1e72-4746-abf7-cea723d4cdb7"), 44, 41, "41-44" },
                    { new Guid("58e73b55-1a05-4a91-aa1f-2388a54cdb65"), 8, 5, "5-8" },
                    { new Guid("5ba6cc09-2b4b-4256-ba39-ead090d6b063"), 28, 25, "25-28" },
                    { new Guid("61b4a0aa-ac0f-428e-81a9-c5e9edaa890f"), 52, 49, "49-52" },
                    { new Guid("64ac7a4a-2665-4ade-b0a1-4867319c31f0"), 96, 93, "93-96" },
                    { new Guid("7191ee17-31ad-4a3d-9ce7-017d5257ad7a"), 88, 85, "85-88" },
                    { new Guid("7369b482-574f-4288-a786-8bc3477053bc"), 4, 0, "0-4" },
                    { new Guid("86ccefe5-9129-4adf-b518-bc709edd68e2"), 100, 97, "97-100" },
                    { new Guid("8baca60b-3c28-414e-b2c2-bf62ac0d33c1"), 76, 73, "73-76" },
                    { new Guid("a41586e6-0e69-49b3-910d-2084dcf6e964"), 80, 77, "77-80" },
                    { new Guid("a66670e9-72d5-4466-8da0-c215a5ed38c9"), 32, 29, "29-32" },
                    { new Guid("bd347f48-8e80-4d39-8f5c-e2e83d8e413c"), 16, 13, "13-16" },
                    { new Guid("c0ec7e1b-1752-4d66-9d20-7f0925888459"), 36, 33, "33-36" },
                    { new Guid("c2591e64-bb34-4085-a5c8-682d9a8fe842"), 68, 65, "65-68" },
                    { new Guid("cd99b77c-7ea8-4add-9f5a-8c31b6bfc29d"), 92, 89, "89-92" },
                    { new Guid("dc1353c5-7d46-4a75-a3ae-14e2acc65498"), 20, 17, "17-20" },
                    { new Guid("e311f60e-eb6f-4a06-aed4-ac23a13db72d"), 40, 37, "37-40" },
                    { new Guid("eb49cae1-bab3-4390-b30d-d7746d60c280"), 56, 53, "53-56" },
                    { new Guid("f717ac0f-e4c8-4ef9-ba8a-cf476d8bce15"), 84, 81, "81-84" },
                    { new Guid("f9bfb8a8-7707-460b-b73d-0fc9699b4307"), 48, 45, "45-48" }
                });

            migrationBuilder.InsertData(
                table: "tblDifficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("4b7373e1-5db3-41a8-93cd-5c10d1f17559"), "Medium" },
                    { new Guid("5e06385e-6837-42f1-8667-edd32ccf581e"), "Easy" },
                    { new Guid("85a2266f-7cd3-4335-add8-f4f44cb80006"), "Practice" },
                    { new Guid("e7549833-df83-43cd-9593-39a3c9c58d29"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("035e1a88-281a-49fb-a960-36f0074986b8"), "HoldingForTournament" },
                    { new Guid("07ebb70a-6a64-4c19-bb1e-929a561c3b6c"), "Active" },
                    { new Guid("8d9fadff-d410-48ce-80d1-655b0ef086fd"), "Inactive" },
                    { new Guid("92dd175f-cd60-47d3-b9d1-49037105eddd"), "Suspended" },
                    { new Guid("d3e1cbd9-fcd4-4588-b93e-62f322930207"), "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("08c0c22f-9368-4188-b702-5bdb6a2754f6"), "Cancelled" },
                    { new Guid("1dcfcb9c-ffde-4adc-8f7e-de66ff9814b4"), "Active" },
                    { new Guid("2db49eac-0362-453b-af73-3a7517eed17d"), "Completed" },
                    { new Guid("7866a3d3-57ff-4b2f-aaec-6953aebe45b3"), "Open" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("1d98ad3f-7aaa-412f-a089-e54839cb14e6"), "10500-10599", 10599, 10500 },
                    { new Guid("49041f92-72f0-4ec2-aa63-fc345d91a3f2"), "10000-10099", 10099, 10000 },
                    { new Guid("5f49b69c-6978-4f7c-b857-49ff4419726c"), "10700-10799", 10799, 10700 },
                    { new Guid("61186c55-8f8e-40e0-8509-a4d0251cf082"), "10800-10899", 10899, 10800 },
                    { new Guid("8232fe28-d95c-4512-a34a-e310c603cca2"), "10400-10499", 10499, 10400 },
                    { new Guid("89300828-122c-4fcf-af57-1798e82871ec"), "11100-11199", 11199, 11100 },
                    { new Guid("8b11595f-366f-42ed-93d3-8d54474d3747"), "10200-10299", 10299, 10200 },
                    { new Guid("93fa4c5a-08c9-4d07-a88b-3baeaa0a8e19"), "10900-10999", 10999, 10900 },
                    { new Guid("a67926c7-daef-4dff-91b0-21c99ec14725"), "10300-10399", 10399, 10300 },
                    { new Guid("b50114d7-e9ff-489f-9044-d452b5889f96"), "11000-11099", 11099, 11000 },
                    { new Guid("b632b8e1-432d-4399-af64-bb334ddcbc4d"), "10100-10199", 10199, 10100 },
                    { new Guid("f22eb21f-c459-4959-8569-f12ec66dc1ad"), "10600-10699", 10699, 10600 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("43ebfa2f-b8f4-4c6e-aad0-5a9878109582"), new Guid("2705a23a-fece-48f2-bd15-503334838eb1"), new Guid("8b11595f-366f-42ed-93d3-8d54474d3747") },
                    { new Guid("53e1deb2-fb5b-4562-ade7-a67efcf15d1d"), new Guid("58e73b55-1a05-4a91-aa1f-2388a54cdb65"), new Guid("49041f92-72f0-4ec2-aa63-fc345d91a3f2") },
                    { new Guid("a358654e-744f-48cf-8d09-8f151747affb"), new Guid("bd347f48-8e80-4d39-8f5c-e2e83d8e413c"), new Guid("b632b8e1-432d-4399-af64-bb334ddcbc4d") }
                });

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("0654eb58-5682-4fe6-a0a4-ccce49e45d6c"), new Guid("5e06385e-6837-42f1-8667-edd32ccf581e") },
                    { new Guid("ba741812-f8cb-42b7-a23f-644199be362c"), new Guid("4b7373e1-5db3-41a8-93cd-5c10d1f17559") },
                    { new Guid("e55904fe-4027-4263-b641-619491162592"), new Guid("85a2266f-7cd3-4335-add8-f4f44cb80006") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, 1 },
                    { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, 0 },
                    { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, 0 },
                    { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, 0 },
                    { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, 0 },
                    { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, 0 },
                    { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, 0 },
                    { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, 0 },
                    { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, 0 },
                    { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, 0 },
                    { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, 0 },
                    { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, 1 },
                    { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, 0 },
                    { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, 0 },
                    { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, 0 },
                    { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, 0 },
                    { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, 0 },
                    { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, 0 },
                    { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, 0 },
                    { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, 0 },
                    { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, 0 },
                    { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, 0 },
                    { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, 1 },
                    { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, 0 },
                    { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, 0 },
                    { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, 0 },
                    { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, 0 },
                    { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, 0 },
                    { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, 0 },
                    { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, 0 },
                    { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, 0 },
                    { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, 0 },
                    { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, 0 },
                    { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, 1 },
                    { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, 0 },
                    { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, 0 },
                    { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, 0 },
                    { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, 0 },
                    { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, 0 },
                    { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, 0 },
                    { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, 0 },
                    { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, 0 },
                    { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, 0 },
                    { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, 0 },
                    { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, 1 },
                    { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, 0 },
                    { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, 0 },
                    { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, 0 },
                    { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, 0 },
                    { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, 0 },
                    { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, 0 },
                    { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, 0 },
                    { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, 0 },
                    { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, 0 },
                    { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, 0 },
                    { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, 1 },
                    { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, 0 },
                    { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, 0 },
                    { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, 0 },
                    { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, 0 },
                    { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, 0 },
                    { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, 0 },
                    { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, 0 },
                    { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, 0 },
                    { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, 0 },
                    { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, 0 },
                    { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, 1 },
                    { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, 0 },
                    { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, 0 },
                    { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, 0 },
                    { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, 0 },
                    { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, 0 },
                    { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, 0 },
                    { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, 0 },
                    { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, 0 },
                    { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, 0 },
                    { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, 0 },
                    { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, 1 },
                    { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, 0 },
                    { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, 0 },
                    { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, 0 },
                    { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, 0 },
                    { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, 0 },
                    { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, 0 },
                    { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, 0 },
                    { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, 0 },
                    { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, 0 },
                    { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, 0 },
                    { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, 1 },
                    { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, 0 },
                    { 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, 0 },
                    { 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, 0 },
                    { 2, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, 0 },
                    { 3, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, 0 },
                    { 4, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, 0 },
                    { 5, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, 0 },
                    { 6, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, 0 },
                    { 7, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, 0 },
                    { 8, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, 0 },
                    { 9, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("0a8d62f9-c1f8-4166-8a43-88acd0e2749f"), 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, "1" },
                    { new Guid("1a0587b7-d3dc-4d99-81cc-e4982cbf7094"), 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, "1" },
                    { new Guid("2b143592-dd96-4dc6-b587-b536784e9830"), 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, "1" },
                    { new Guid("2e2325f1-dad5-4cac-b42c-dff83633c313"), 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, "1" },
                    { new Guid("32aa478b-4229-44a0-b3ea-381089dfceac"), 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 1, "1" },
                    { new Guid("35c73e33-76c7-4b1e-95a8-6e6787f03297"), 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 4, "1" },
                    { new Guid("5264be52-9896-4a02-8bee-7eab1484d850"), 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, "1" },
                    { new Guid("56d172d3-6e4c-4ba4-8a5b-b719d85b5998"), 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, "1" },
                    { new Guid("67eacfeb-bd69-49f9-8fc8-5f0587be4d7c"), 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 5, "1" },
                    { new Guid("6aa09e84-7cae-4008-95b6-5dfebc46a7f2"), 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 8, "1" },
                    { new Guid("73990605-7541-49f2-be16-612d2dad8e5b"), 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, "1" },
                    { new Guid("8d4e5c04-e419-414b-ad60-38ab3c02524a"), 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 2, "1" },
                    { new Guid("90d28b74-5058-4fa6-8b1b-f40c3621253e"), 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, "1" },
                    { new Guid("b066d8a4-36b6-4047-beb2-cfff51dd0b72"), 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 9, "1" },
                    { new Guid("cd70de9a-5080-43ae-8a57-61af7383a61f"), 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, "1" },
                    { new Guid("d222866e-8db1-4a81-8e1d-b0b872f58155"), 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 7, "1" },
                    { new Guid("d537b1c1-1537-4adc-8239-0344c1e627e4"), 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 3, "1" },
                    { new Guid("e649db7b-4b62-412e-9b43-ba306529ab60"), 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 0, "1" },
                    { new Guid("ef5fe752-1ecc-409c-bc40-e08bf6ed7cba"), 1, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, "1" },
                    { new Guid("f1afc527-547d-4380-a1be-2678dfcde392"), 0, new Guid("e55904fe-4027-4263-b641-619491162592"), 6, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("17255d1f-9334-4547-80a7-0f69896b3594"), 40, new Guid("320f9d71-58e3-4070-93bc-db9e99efa1fd"), new Guid("a358654e-744f-48cf-8d09-8f151747affb"), new DateOnly(1985, 10, 1), 120, "charlie@test.com", null, 2, null, "Charlie", 10001, new Guid("b632b8e1-432d-4399-af64-bb334ddcbc4d"), "hashed" },
                    { new Guid("adb31776-f007-4c6b-a8b6-59a8de884bd9"), 15, new Guid("bd347f48-8e80-4d39-8f5c-e2e83d8e413c"), new Guid("53e1deb2-fb5b-4562-ade7-a67efcf15d1d"), new DateOnly(2010, 5, 1), 90, "bravo@test.com", null, 1, null, "Bravo", 15000, new Guid("49041f92-72f0-4ec2-aa63-fc345d91a3f2"), "hashed" },
                    { new Guid("dc4c707e-963d-4897-9c55-ae499dd492d5"), 26, new Guid("5ba6cc09-2b4b-4256-ba39-ead090d6b063"), new Guid("43ebfa2f-b8f4-4c6e-aad0-5a9878109582"), new DateOnly(2000, 1, 1), 150, "alpha@test.com", null, 4, null, "Alpha", 90210, new Guid("8b11595f-366f-42ed-93d3-8d54474d3747"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("69fe6218-70ce-446e-a1f0-609074f04646"), new Guid("43ebfa2f-b8f4-4c6e-aad0-5a9878109582"), new DateTime(2026, 3, 31, 14, 7, 57, 737, DateTimeKind.Local).AddTicks(751), new DateTime(2026, 4, 14, 14, 7, 57, 740, DateTimeKind.Local).AddTicks(3113), 10000000, 0m, new DateTime(2026, 3, 31, 14, 7, 57, 740, DateTimeKind.Local).AddTicks(2463), 0, new Guid("1dcfcb9c-ffde-4adc-8f7e-de66ff9814b4") },
                    { new Guid("c6ff04c5-e5d2-4183-903e-818c90979896"), new Guid("53e1deb2-fb5b-4562-ade7-a67efcf15d1d"), new DateTime(2026, 3, 31, 14, 7, 57, 740, DateTimeKind.Local).AddTicks(4525), new DateTime(2026, 4, 14, 14, 7, 57, 740, DateTimeKind.Local).AddTicks(4538), 10, 70m, new DateTime(2026, 3, 31, 14, 7, 57, 740, DateTimeKind.Local).AddTicks(4536), 0, new Guid("1dcfcb9c-ffde-4adc-8f7e-de66ff9814b4") },
                    { new Guid("d3b46c29-5671-495d-b838-a88140fcd824"), new Guid("53e1deb2-fb5b-4562-ade7-a67efcf15d1d"), new DateTime(2026, 3, 31, 14, 7, 57, 740, DateTimeKind.Local).AddTicks(4544), new DateTime(2026, 4, 14, 14, 7, 57, 740, DateTimeKind.Local).AddTicks(4547), 10, 70m, new DateTime(2026, 3, 31, 14, 7, 57, 740, DateTimeKind.Local).AddTicks(4546), 0, new Guid("1dcfcb9c-ffde-4adc-8f7e-de66ff9814b4") }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("a4cd539c-0881-4313-9337-e0042f8db157"), 45m, 1, new Guid("69fe6218-70ce-446e-a1f0-609074f04646") },
                    { new Guid("a9c17e79-01b3-4098-8588-db91d1cc6dc2"), 5m, 3, new Guid("69fe6218-70ce-446e-a1f0-609074f04646") },
                    { new Guid("e2d6fa89-5a70-4ed9-b81b-101ca3a4941f"), 10m, 2, new Guid("69fe6218-70ce-446e-a1f0-609074f04646") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "PlayerId" },
                values: new object[] { new Guid("16f70184-687e-4900-8144-1a05d3447abc"), new Guid("dc4c707e-963d-4897-9c55-ae499dd492d5") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("e355d896-7cee-4fd7-87dc-21ebf70e25ba"), true, new DateTime(2026, 3, 31, 19, 7, 57, 786, DateTimeKind.Utc).AddTicks(8391), null, null, new Guid("dc4c707e-963d-4897-9c55-ae499dd492d5"), new DateTime(2026, 2, 28, 14, 7, 57, 786, DateTimeKind.Local).AddTicks(9511), new Guid("07ebb70a-6a64-4c19-bb1e-929a561c3b6c") });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("6db5cc3f-92d2-4393-864e-f241a155a990"), 100.0, new DateTime(2026, 3, 31, 14, 7, 57, 783, DateTimeKind.Local).AddTicks(9725), 500.0, 20.0, new Guid("dc4c707e-963d-4897-9c55-ae499dd492d5") },
                    { new Guid("f00f4b63-07d8-4fb5-b9f5-772395e9b08a"), 50.0, new DateTime(2026, 3, 31, 14, 7, 57, 784, DateTimeKind.Local).AddTicks(308), 200.0, 10.0, new Guid("adb31776-f007-4c6b-a8b6-59a8de884bd9") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("c3296465-1a31-40cf-9880-c10a74c610cd"), new Guid("e55904fe-4027-4263-b641-619491162592"), false, 0, 10, new Guid("16f70184-687e-4900-8144-1a05d3447abc") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("d201e885-3eab-442e-bdc9-fe88c4986972"), false, new DateTime(2026, 3, 31, 14, 7, 57, 810, DateTimeKind.Local).AddTicks(1683), new Guid("dc4c707e-963d-4897-9c55-ae499dd492d5"), new Guid("c3296465-1a31-40cf-9880-c10a74c610cd"), new DateTime(2026, 3, 31, 14, 2, 57, 810, DateTimeKind.Local).AddTicks(1091) });
        }
    }
}
