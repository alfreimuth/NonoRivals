using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class DoItAgainDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_tblAgeZipBrackets_AgeBracketId",
                table: "tblAgeZipBrackets");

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

            migrationBuilder.AddColumn<int>(
                name: "League",
                table: "tblPlayers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PendingLeague",
                table: "tblPlayers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PendingLeagueEffectiveDateUtc",
                table: "tblPlayers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "League",
                table: "tblAgeZipBrackets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "tblFakePaymentProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CardholderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpirationMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpirationYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cvv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BillingZip = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFakePaymentProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblFakePaymentProfiles_tblPlayers_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "tblPlayers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("01a06c02-ffee-4522-bb8f-4577af793714"), 68, 65, "65-68" },
                    { new Guid("1159edab-7458-4096-8afc-4de5cc01472c"), 32, 29, "29-32" },
                    { new Guid("1267248e-4025-4c2b-8eb9-0b80bb56b689"), 96, 93, "93-96" },
                    { new Guid("205bec1e-6e0e-40b9-acc9-e18640f3eb78"), 64, 61, "61-64" },
                    { new Guid("346b5b24-8897-4494-958e-2c4f121c96ce"), 56, 53, "53-56" },
                    { new Guid("3bbce8ae-997e-4f19-890e-dda0906deaaa"), 60, 57, "57-60" },
                    { new Guid("6341693b-e2e5-494d-99d8-7053f23970fe"), 24, 21, "21-24" },
                    { new Guid("6f44b979-c187-4921-9230-ba626acaaee0"), 28, 25, "25-28" },
                    { new Guid("7dbdc29d-b7cd-4afc-91ec-46a4bc43ad46"), 20, 17, "17-20" },
                    { new Guid("7fcfb608-121c-4411-a6b6-cf5103d9a970"), 52, 49, "49-52" },
                    { new Guid("909b5647-f91f-47fb-a42f-356c2ac7c5e1"), 36, 33, "33-36" },
                    { new Guid("9ff78698-5afa-4df9-938d-aef6a258e8dc"), 48, 45, "45-48" },
                    { new Guid("a241bb24-d3d9-4c2b-a198-27dcd9d1cc5e"), 80, 77, "77-80" },
                    { new Guid("a45299bc-da7b-4185-8771-7b98a0534bc0"), 4, 0, "0-4" },
                    { new Guid("a686839a-a0e5-4e9f-b5ed-0d6314775965"), 84, 81, "81-84" },
                    { new Guid("b3cd5d3f-a171-41e9-b78b-685448cd30f6"), 8, 5, "5-8" },
                    { new Guid("c2bb1c82-a3a0-465f-ba85-dc85765bb0fc"), 44, 41, "41-44" },
                    { new Guid("c88d2964-10a1-488a-b9d6-9fb7ae6f47af"), 12, 9, "9-12" },
                    { new Guid("dba71bea-ddc1-465d-b251-eab178af94a9"), 76, 73, "73-76" },
                    { new Guid("df9b7f19-fd09-44da-b908-67c0474e015d"), 40, 37, "37-40" },
                    { new Guid("e148c21d-82b6-485b-b043-8c7e0d5fda61"), 100, 97, "97-100" },
                    { new Guid("e4cf1b92-7d4e-4621-ab70-59754b9791e1"), 88, 85, "85-88" },
                    { new Guid("e641234b-f32a-45c3-a159-a876edbc255e"), 72, 69, "69-72" },
                    { new Guid("efc2be35-7d3f-401f-9204-eb74a1177c70"), 16, 13, "13-16" },
                    { new Guid("f4216087-aff0-46d5-9a7c-12bacb9932ee"), 92, 89, "89-92" }
                });

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 1,
                column: "Id",
                value: new Guid("b3ec2a49-1d14-45a8-82e5-b240683d6d35"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 2,
                column: "Id",
                value: new Guid("1d572f5c-107d-4020-8cff-e7054e4adf08"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 3,
                column: "Id",
                value: new Guid("40d4a8b0-54b9-4a1f-a659-7d6f28ca59a7"));

            migrationBuilder.UpdateData(
                table: "tblDifficulties",
                keyColumn: "Ids",
                keyValue: 4,
                column: "Id",
                value: new Guid("6d4d488f-56e6-4d47-978e-7f0da063ae53"));

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("1ca50389-14c0-4889-af0d-19c9719446ea"), 2 },
                    { new Guid("2be7b9e6-fa10-4e2a-bf6b-a4c40afd877d"), 3 },
                    { new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("a1d76eaf-9dd9-492e-b07f-4776dff0a2d6"), "Active" },
                    { new Guid("b137dbde-2841-4526-92bc-75b96a366483"), "Suspended" },
                    { new Guid("bba18741-00ee-4cc2-8137-b6685297c661"), "Inactive" },
                    { new Guid("ce9783b3-18a1-488f-be5f-820706b9f4ec"), "HoldingForTournament" },
                    { new Guid("d22765e6-b08c-4dee-9ecc-e85e77cc57f5"), "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("02515850-3ecb-41fc-b635-8cd4cd219c5d"), "Open" },
                    { new Guid("28ad1948-96c3-4d9d-b31a-69bd720109e2"), "Completed" },
                    { new Guid("55523df1-06fe-4474-a1b6-651bd9b5bcbf"), "Cancelled" },
                    { new Guid("c687943e-5cb3-4b4b-953c-a4bd0c238114"), "Active" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("07342c23-0438-402d-bfb7-5bbd63266743"), "08000-08999", 8999, 8000 },
                    { new Guid("0c1c5a30-8a7c-4a98-9db8-c4031bfdceec"), "64000-64999", 64999, 64000 },
                    { new Guid("0d17868c-1d2e-4d89-b66b-50cb692a7048"), "03000-03999", 3999, 3000 },
                    { new Guid("0fb7524a-76a4-43ef-81b3-8bd8dfb3db65"), "48000-48999", 48999, 48000 },
                    { new Guid("130eb1ad-2f89-4456-8167-c273eb413e79"), "70000-70999", 70999, 70000 },
                    { new Guid("14b80d46-c33b-4540-b063-d97096d38e71"), "06000-06999", 6999, 6000 },
                    { new Guid("18fbebe1-36dc-4111-ac80-9cf513ab4c2f"), "05000-05999", 5999, 5000 },
                    { new Guid("1ae82026-0d10-4950-b5e5-adfdc4bdb54c"), "02000-02999", 2999, 2000 },
                    { new Guid("1dd1df71-ff4f-4e75-86ad-98a45a41ad34"), "29000-29999", 29999, 29000 },
                    { new Guid("2042d12b-f303-4039-943d-130ea14f0749"), "81000-81999", 81999, 81000 },
                    { new Guid("204bd57f-8cca-44ce-962e-6be097fec7f0"), "30000-30999", 30999, 30000 },
                    { new Guid("21e6fe6d-5cdf-4f4f-afef-b86e72354e14"), "71000-71999", 71999, 71000 },
                    { new Guid("22ffc8d2-7eaa-449b-ae4f-296b18867c3b"), "72000-72999", 72999, 72000 },
                    { new Guid("23c6b61a-ce3e-44da-90d0-8428d8ab5ab6"), "75000-75999", 75999, 75000 },
                    { new Guid("26136eae-8e18-4f32-af76-1563573d0d66"), "12000-12999", 12999, 12000 },
                    { new Guid("2980fef6-79d7-4b3a-989b-b5eb8a924ab9"), "46000-46999", 46999, 46000 },
                    { new Guid("2cf55d4c-d100-4af9-bdaa-24dea8709582"), "09000-09999", 9999, 9000 },
                    { new Guid("2dccba32-a303-47cc-9d6e-8585003f21ed"), "98000-98999", 98999, 98000 },
                    { new Guid("2e6c2c28-285d-4593-9452-7305cf715c88"), "69000-69999", 69999, 69000 },
                    { new Guid("30e27f31-1a6b-4078-a1f7-7de58f4cb94f"), "97000-97999", 97999, 97000 },
                    { new Guid("31114679-be51-40ff-ba14-72e6eae6a714"), "44000-44999", 44999, 44000 },
                    { new Guid("332dcd69-a738-49fd-b44a-d5921c132c5a"), "40000-40999", 40999, 40000 },
                    { new Guid("34f6e22c-8d43-4976-95fb-7ccd0f989ca3"), "83000-83999", 83999, 83000 },
                    { new Guid("36c4447f-eb59-4949-9e47-8cb885e98e86"), "60000-60999", 60999, 60000 },
                    { new Guid("3a112c4a-0019-4d81-8085-b33bc47bb41f"), "68000-68999", 68999, 68000 },
                    { new Guid("3b73a35d-8d99-45ac-a332-37423cc031c4"), "86000-86999", 86999, 86000 },
                    { new Guid("4096c079-e60f-4182-b9c3-2badedbe0e5c"), "17000-17999", 17999, 17000 },
                    { new Guid("4181f346-8cfe-4b1a-9f88-7b2e29feb0ea"), "53000-53999", 53999, 53000 },
                    { new Guid("42b6b4ba-889a-4283-9d1f-71415678c83f"), "84000-84999", 84999, 84000 },
                    { new Guid("49678ba6-ba3a-4316-91fc-d75da91914cf"), "11000-11999", 11999, 11000 },
                    { new Guid("4b92d7c1-751a-4713-926c-4cb70920f122"), "90000-90999", 90999, 90000 },
                    { new Guid("4d7f8b46-b2f1-4165-a4f7-452c815422bb"), "31000-31999", 31999, 31000 },
                    { new Guid("54c39789-d98a-4306-be73-99785fe48018"), "36000-36999", 36999, 36000 },
                    { new Guid("555e986d-ba10-4675-bf4d-8a8d49808831"), "14000-14999", 14999, 14000 },
                    { new Guid("5a1b2a0f-0aac-4b1b-ac00-eb63a41fcc2f"), "63000-63999", 63999, 63000 },
                    { new Guid("6074996a-1d9c-4f88-b02a-6db504264134"), "77000-77999", 77999, 77000 },
                    { new Guid("63aafca3-a7aa-429f-8788-6f56151b7e2e"), "73000-73999", 73999, 73000 },
                    { new Guid("68b497dc-1fe8-4b2c-a317-a2a6e74f2861"), "25000-25999", 25999, 25000 },
                    { new Guid("6a149340-44d6-41da-b4cd-7e88a8c482b9"), "66000-66999", 66999, 66000 },
                    { new Guid("6e5b5fec-5a4b-4ab4-bebd-fe27ea5fe871"), "41000-41999", 41999, 41000 },
                    { new Guid("6f4e6e0d-d213-4dc4-8340-2c996fb8a45d"), "15000-15999", 15999, 15000 },
                    { new Guid("7029a075-f91c-4b21-910c-b654189fc9b1"), "95000-95999", 95999, 95000 },
                    { new Guid("75456d96-4ca9-4390-8a31-f08b4f262bd4"), "50000-50999", 50999, 50000 },
                    { new Guid("7c9ff6ac-72f1-4fe6-97d9-5f189ba13891"), "65000-65999", 65999, 65000 },
                    { new Guid("806a1b17-ad6b-4b63-80d0-3f2a3b3a01ed"), "99000-99999", 99999, 99000 },
                    { new Guid("831ae595-a978-4786-8ad7-c36c243e4174"), "85000-85999", 85999, 85000 },
                    { new Guid("83227165-4ceb-41b1-8d02-7bea422ef041"), "20000-20999", 20999, 20000 },
                    { new Guid("8351f8fd-1ea0-4d89-aade-955ec2b3e6b5"), "56000-56999", 56999, 56000 },
                    { new Guid("86cfd61f-b5e3-4121-aeb2-c83b8befff7d"), "51000-51999", 51999, 51000 },
                    { new Guid("8a4ee4e9-ee9c-45a3-96f2-3ba8303c489e"), "67000-67999", 67999, 67000 },
                    { new Guid("8acad94b-4c2d-45d0-bf5e-0a1f8a67ba35"), "57000-57999", 57999, 57000 },
                    { new Guid("8f2f1adb-0787-4552-8943-e40c15a91e17"), "49000-49999", 49999, 49000 },
                    { new Guid("8f779497-407a-4f0c-b943-0e2c32e0d4d7"), "35000-35999", 35999, 35000 },
                    { new Guid("9182e264-af2e-4d5c-8413-1145b60f43d2"), "22000-22999", 22999, 22000 },
                    { new Guid("96b09f4e-754f-4c8d-848e-77e9355aa239"), "21000-21999", 21999, 21000 },
                    { new Guid("a18a2d00-f76b-4e1f-9bee-b3c4a8dc5f06"), "91000-91999", 91999, 91000 },
                    { new Guid("a22f993e-caf9-4eea-8974-a0822299239d"), "78000-78999", 78999, 78000 },
                    { new Guid("a4eb9932-7cf7-475a-8ee4-5102fa9a4543"), "00000-00999", 10999, 0 },
                    { new Guid("a57de69c-102b-49a4-bcf0-9a55a585ed46"), "96000-96999", 96999, 96000 },
                    { new Guid("aa8d1b22-b704-4463-9c42-5fea1eb09e22"), "45000-45999", 45999, 45000 },
                    { new Guid("ab3b06f9-28d1-4c25-956b-15eb53385fc3"), "94000-94999", 94999, 94000 },
                    { new Guid("ae50ac19-9ae2-469b-b6c1-14dfa6497ca5"), "82000-82999", 82999, 82000 },
                    { new Guid("b1bd5ea1-eaba-439f-90d6-586bc4b7055b"), "62000-62999", 62999, 62000 },
                    { new Guid("b1df3d5a-e735-47bd-90f4-2cfb13f6593a"), "37000-37999", 37999, 37000 },
                    { new Guid("b488a773-3914-4a01-952d-2a663c36cb2b"), "07000-07999", 7999, 7000 },
                    { new Guid("b55add9f-a778-4857-bb64-e2f755baa4e2"), "74000-74999", 74999, 74000 },
                    { new Guid("b9da4171-6723-4b7a-876e-22e4237e7d66"), "80000-80999", 80999, 80000 },
                    { new Guid("bc942eb6-6475-4175-9d7b-0a29f2dc72ea"), "39000-39999", 39999, 39000 },
                    { new Guid("c0f319d5-fdfa-4830-ac69-b4ad9ad08189"), "88000-88999", 88999, 88000 },
                    { new Guid("c4567922-7168-49d6-ba38-36b6d2da747e"), "19000-19999", 19999, 19000 },
                    { new Guid("c548744e-d02e-44eb-b046-bf005f492399"), "87000-87999", 87999, 87000 },
                    { new Guid("c550c0f9-c7ca-4982-bd67-94b2d5e2ce05"), "52000-52999", 52999, 52000 },
                    { new Guid("c5a3f78e-232e-41cb-8329-bbf070dbeb02"), "13000-13999", 13999, 13000 },
                    { new Guid("cc153f14-d1be-4f82-a0af-6ea284535966"), "34000-34999", 34999, 34000 },
                    { new Guid("cc6a7f2c-57e9-4d78-9f53-02b626abebd3"), "01000-01999", 1999, 1000 },
                    { new Guid("ce704bc0-af89-4584-82dc-9185ad9dd003"), "89000-89999", 89999, 89000 },
                    { new Guid("d1b7be41-fb0c-4f2e-bb44-26fc606aebc9"), "43000-43999", 43999, 43000 },
                    { new Guid("d1ebe892-704c-4897-b821-bec5c12f5575"), "55000-55999", 55999, 55000 },
                    { new Guid("d357fcb1-d420-4944-9d5d-a2e7717e8e01"), "38000-38999", 38999, 38000 },
                    { new Guid("d49284f0-5fee-4f3c-9acd-c2e2505f2ce2"), "58000-58999", 58999, 58000 },
                    { new Guid("d4ff0385-bbf5-432a-ab4d-38bb83b1a7f6"), "47000-47999", 47999, 47000 },
                    { new Guid("d5610994-649b-4b65-ba39-7db041601de0"), "76000-76999", 76999, 76000 },
                    { new Guid("d878879b-4880-4bc4-b7cd-d7a18ec21971"), "32000-32999", 32999, 32000 },
                    { new Guid("daf3944f-8b19-4930-97ab-cb6a2df40d1f"), "26000-26999", 26999, 26000 },
                    { new Guid("de2279bc-6968-4444-ac1d-1af31dd69d4b"), "93000-93999", 93999, 93000 },
                    { new Guid("e3c45686-35e5-4e47-a258-0e355d6a5c8d"), "54000-54999", 54999, 54000 },
                    { new Guid("e461591a-0c79-421a-8a57-dfa48300c8c4"), "61000-61999", 61999, 61000 },
                    { new Guid("e55c161c-01f6-4edf-83a2-7486d97b6829"), "04000-04999", 4999, 4000 },
                    { new Guid("e63128a2-69d4-4715-90bf-59d7a0fc9067"), "27000-27999", 27999, 27000 },
                    { new Guid("e8183f0d-52f7-4724-9e2f-93dc6906962a"), "16000-16999", 16999, 16000 },
                    { new Guid("ed714054-556a-44ec-ba94-41bbd196ac84"), "23000-23999", 23999, 23000 },
                    { new Guid("ef83d3cb-5213-4fb9-a1ae-1b8db16f1009"), "33000-33999", 33999, 33000 },
                    { new Guid("efc4c871-4056-4371-8828-d42c71586309"), "42000-42999", 42999, 42000 },
                    { new Guid("f2ee1ed8-2474-4f9e-9084-c761710a3c1c"), "92000-92999", 92999, 92000 },
                    { new Guid("f3072bee-de37-4d24-abf8-8d1f52b1c9a5"), "18000-18999", 18999, 18000 },
                    { new Guid("f5126dda-2737-49cb-90fa-fc18bd6e1cc4"), "24000-24999", 24999, 24000 },
                    { new Guid("fd4e3761-13df-4be4-9d4b-eb6051536544"), "10000-10999", 10999, 10000 },
                    { new Guid("fdffab77-3fed-4e4f-b26d-4380985b4315"), "79000-79999", 79999, 79000 },
                    { new Guid("fe7d0d94-0dc0-41ab-948a-4077eabba11f"), "28000-28999", 28999, 28000 },
                    { new Guid("ff966dfa-bcdc-4e60-9e1d-cbdfdc4c1dba"), "59000-59999", 59999, 59000 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "League", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("373fac72-f37c-4ca0-9375-0ece84be5d68"), new Guid("b3cd5d3f-a171-41e9-b78b-685448cd30f6"), 0, new Guid("fd4e3761-13df-4be4-9d4b-eb6051536544") },
                    { new Guid("763a5136-664a-4b58-9d8c-47a4058c2dee"), new Guid("c88d2964-10a1-488a-b9d6-9fb7ae6f47af"), 0, new Guid("26136eae-8e18-4f32-af76-1563573d0d66") },
                    { new Guid("c16af1e0-7f61-419f-8acc-fb4b15e4318b"), new Guid("efc2be35-7d3f-401f-9204-eb74a1177c70"), 0, new Guid("49678ba6-ba3a-4316-91fc-d75da91914cf") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, 1 },
                    { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, 0 },
                    { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, 0 },
                    { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, 0 },
                    { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, 0 },
                    { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, 0 },
                    { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, 0 },
                    { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, 0 },
                    { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, 0 },
                    { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, 0 },
                    { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, 0 },
                    { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, 1 },
                    { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, 0 },
                    { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, 0 },
                    { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, 0 },
                    { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, 0 },
                    { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, 0 },
                    { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, 0 },
                    { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, 0 },
                    { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, 0 },
                    { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, 0 },
                    { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, 0 },
                    { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, 1 },
                    { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, 0 },
                    { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, 0 },
                    { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, 0 },
                    { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, 0 },
                    { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, 0 },
                    { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, 0 },
                    { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, 0 },
                    { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, 0 },
                    { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, 0 },
                    { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, 0 },
                    { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, 1 },
                    { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, 0 },
                    { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, 0 },
                    { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, 0 },
                    { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, 0 },
                    { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, 0 },
                    { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, 0 },
                    { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, 0 },
                    { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, 0 },
                    { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, 0 },
                    { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, 0 },
                    { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, 1 },
                    { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, 0 },
                    { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, 0 },
                    { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, 0 },
                    { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, 0 },
                    { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, 0 },
                    { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, 0 },
                    { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, 0 },
                    { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, 0 },
                    { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, 0 },
                    { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, 0 },
                    { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, 1 },
                    { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, 0 },
                    { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, 0 },
                    { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, 0 },
                    { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, 0 },
                    { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, 0 },
                    { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, 0 },
                    { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, 0 },
                    { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, 0 },
                    { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, 0 },
                    { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, 0 },
                    { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, 1 },
                    { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, 0 },
                    { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, 0 },
                    { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, 0 },
                    { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, 0 },
                    { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, 0 },
                    { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, 0 },
                    { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, 0 },
                    { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, 0 },
                    { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, 0 },
                    { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, 0 },
                    { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, 1 },
                    { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, 0 },
                    { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, 0 },
                    { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, 0 },
                    { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, 0 },
                    { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, 0 },
                    { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, 0 },
                    { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, 0 },
                    { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, 0 },
                    { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, 0 },
                    { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, 0 },
                    { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, 1 },
                    { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, 0 },
                    { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, 0 },
                    { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, 0 },
                    { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, 0 },
                    { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, 0 },
                    { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, 0 },
                    { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, 0 },
                    { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, 0 },
                    { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, 0 },
                    { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, 0 },
                    { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("1dcd06a7-4514-4ff4-80c2-548473666dc5"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, "1" },
                    { new Guid("1e299c31-9d40-45bb-af99-3fd82da2b9e4"), 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, "1" },
                    { new Guid("3966f769-98d3-4f12-990f-5a264895841a"), 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, "1" },
                    { new Guid("48aeaced-d210-472f-b943-0a8382c35dfd"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3, "1" },
                    { new Guid("49191a39-bbd7-4037-b41c-5917d38eac98"), 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, "1" },
                    { new Guid("4d84cc43-d2a3-461c-a858-197fb0a46bce"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, "1" },
                    { new Guid("4d9fe801-f86f-432e-a8e5-6713d94c83a8"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, "1" },
                    { new Guid("6035e9c0-877a-4405-a17f-866f43ffb9fb"), 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, "1" },
                    { new Guid("6f7cea89-ef7e-48c3-9c49-ad6a106b2fcd"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, "1" },
                    { new Guid("7b5bc1b5-399e-4f59-9d3f-7f0b172b97f9"), 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7, "1" },
                    { new Guid("8a46056a-f52f-474a-a6db-46c295df51ab"), 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0, "1" },
                    { new Guid("8eceb84b-a9a2-421f-bb00-f53eff640a4c"), 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, "1" },
                    { new Guid("94400711-df2c-4f29-8d36-88c9b0bc45c7"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4, "1" },
                    { new Guid("9e8005f7-6117-44a0-8560-3b7536569e1b"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6, "1" },
                    { new Guid("b69e6456-9bd9-4c4b-a7d3-af942fee7ad6"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9, "1" },
                    { new Guid("c4582b56-dcb3-484d-85f3-23fcabe5595a"), 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, "1" },
                    { new Guid("c4e519d2-c4c8-4559-99c7-920f9ecbfb22"), 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1, "1" },
                    { new Guid("d483f3a1-736d-4f02-9e87-074323e21187"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8, "1" },
                    { new Guid("e57ad47d-20e8-4a34-a32f-1a28ef1293e3"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5, "1" },
                    { new Guid("fc8705f9-bcca-4091-bed1-d96d1ffaece3"), 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "DifficultyId", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("3e04ef1c-e57b-4031-a5bc-531805b40a98"), 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), false, 0, 10, new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("1360287c-3065-479d-a49f-b723b0554e08"), new Guid("763a5136-664a-4b58-9d8c-47a4058c2dee"), new DateTime(2026, 5, 5, 15, 39, 0, 931, DateTimeKind.Local).AddTicks(304), new DateTime(2026, 5, 19, 15, 39, 0, 938, DateTimeKind.Local).AddTicks(9464), 10, 0m, new DateTime(2026, 5, 5, 15, 39, 0, 938, DateTimeKind.Local).AddTicks(5480), 0, new Guid("c687943e-5cb3-4b4b-953c-a4bd0c238114") },
                    { new Guid("147e2b16-e16f-4047-a9de-a71dc920a6b0"), new Guid("373fac72-f37c-4ca0-9375-0ece84be5d68"), new DateTime(2026, 5, 5, 15, 39, 0, 939, DateTimeKind.Local).AddTicks(9188), new DateTime(2026, 5, 19, 15, 39, 0, 939, DateTimeKind.Local).AddTicks(9233), 10, 70m, new DateTime(2026, 5, 5, 15, 39, 0, 939, DateTimeKind.Local).AddTicks(9227), 0, new Guid("c687943e-5cb3-4b4b-953c-a4bd0c238114") },
                    { new Guid("f4aec305-adda-4758-93c1-be1f4bf60a77"), new Guid("373fac72-f37c-4ca0-9375-0ece84be5d68"), new DateTime(2026, 5, 5, 15, 39, 0, 939, DateTimeKind.Local).AddTicks(9068), new DateTime(2026, 5, 19, 15, 39, 0, 939, DateTimeKind.Local).AddTicks(9180), 10, 70m, new DateTime(2026, 5, 5, 15, 39, 0, 939, DateTimeKind.Local).AddTicks(9177), 0, new Guid("c687943e-5cb3-4b4b-953c-a4bd0c238114") }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "League", "PendingLeague", "PendingLeagueEffectiveDateUtc", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("4ce0d8df-e069-4eab-afb5-e6c526910f1a"), 26, new Guid("6f44b979-c187-4921-9230-ba626acaaee0"), new Guid("763a5136-664a-4b58-9d8c-47a4058c2dee"), new DateOnly(2000, 1, 1), 0, "alpha@test.com", null, 0, null, null, 4, new Guid("1360287c-3065-479d-a49f-b723b0554e08"), "Alpha", 90210, new Guid("26136eae-8e18-4f32-af76-1563573d0d66"), "YxhVOJnarilBcYwCUIru6TivGhw=" },
                    { new Guid("582d36b5-c360-4176-8d6e-88c2c6329ce4"), 16, new Guid("efc2be35-7d3f-401f-9204-eb74a1177c70"), new Guid("763a5136-664a-4b58-9d8c-47a4058c2dee"), new DateOnly(2010, 5, 1), 0, "bravo@test.com", null, 0, null, null, 1, new Guid("1360287c-3065-479d-a49f-b723b0554e08"), "Bravo", 15000, new Guid("fd4e3761-13df-4be4-9d4b-eb6051536544"), "hashed" },
                    { new Guid("a03f9f3e-1099-4547-aece-84176886d3ff"), 40, new Guid("6341693b-e2e5-494d-99d8-7053f23970fe"), new Guid("763a5136-664a-4b58-9d8c-47a4058c2dee"), new DateOnly(1985, 10, 1), 0, "charlie@test.com", null, 0, null, null, 2, new Guid("1360287c-3065-479d-a49f-b723b0554e08"), "Charlie", 10001, new Guid("49678ba6-ba3a-4316-91fc-d75da91914cf"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("3fcfdf20-96ab-4d0a-b30d-9576be3adf44"), 5m, 3, new Guid("1360287c-3065-479d-a49f-b723b0554e08") },
                    { new Guid("82be72cb-94be-4925-9cdc-8a6a8f8a2e53"), 45m, 1, new Guid("1360287c-3065-479d-a49f-b723b0554e08") },
                    { new Guid("cdc934bd-068b-40e0-bcb2-8dfee5600ce3"), 10m, 2, new Guid("1360287c-3065-479d-a49f-b723b0554e08") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "CurrentScore", "DifficultyId", "FilledCells", "IsActive", "MarkedCells", "Mistakes", "PlayerId", "PuzzleId" },
                values: new object[] { new Guid("7213ab9a-a7f4-491f-a68b-88828371d585"), 0, 1, "", true, "", 0, new Guid("4ce0d8df-e069-4eab-afb5-e6c526910f1a"), new Guid("3e04ef1c-e57b-4031-a5bc-531805b40a98") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("ccc38afa-76fd-4457-9e89-15665658b712"), true, new DateTime(2026, 5, 5, 20, 39, 1, 109, DateTimeKind.Utc).AddTicks(6573), null, null, new Guid("4ce0d8df-e069-4eab-afb5-e6c526910f1a"), new DateTime(2026, 4, 5, 15, 39, 1, 110, DateTimeKind.Local).AddTicks(953), new Guid("a1d76eaf-9dd9-492e-b07f-4776dff0a2d6") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("99d23a14-818a-4ed1-967c-e91544f339c7"), false, new DateTime(2026, 5, 5, 15, 39, 1, 151, DateTimeKind.Local).AddTicks(5465), new Guid("4ce0d8df-e069-4eab-afb5-e6c526910f1a"), new Guid("3e04ef1c-e57b-4031-a5bc-531805b40a98"), new DateTime(2026, 5, 5, 15, 34, 1, 151, DateTimeKind.Local).AddTicks(3806) });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("04fc1c4c-53ed-480f-9adc-16e284d7b2db"), 50.0, new DateTime(2026, 5, 5, 15, 39, 1, 100, DateTimeKind.Local).AddTicks(5488), 200.0, 10.0, new Guid("582d36b5-c360-4176-8d6e-88c2c6329ce4") },
                    { new Guid("3b33718c-3a38-484c-b67a-40f281be820a"), 100.0, new DateTime(2026, 5, 5, 15, 39, 1, 100, DateTimeKind.Local).AddTicks(4739), 500.0, 20.0, new Guid("4ce0d8df-e069-4eab-afb5-e6c526910f1a") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblAgeZipBrackets_AgeBracketId_ZipBracketId_League",
                table: "tblAgeZipBrackets",
                columns: new[] { "AgeBracketId", "ZipBracketId", "League" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblFakePaymentProfiles_PlayerId",
                table: "tblFakePaymentProfiles",
                column: "PlayerId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblFakePaymentProfiles");

            migrationBuilder.DropIndex(
                name: "IX_tblAgeZipBrackets_AgeBracketId_ZipBracketId_League",
                table: "tblAgeZipBrackets");

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("01a06c02-ffee-4522-bb8f-4577af793714"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1159edab-7458-4096-8afc-4de5cc01472c"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1267248e-4025-4c2b-8eb9-0b80bb56b689"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("205bec1e-6e0e-40b9-acc9-e18640f3eb78"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("346b5b24-8897-4494-958e-2c4f121c96ce"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3bbce8ae-997e-4f19-890e-dda0906deaaa"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7dbdc29d-b7cd-4afc-91ec-46a4bc43ad46"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7fcfb608-121c-4411-a6b6-cf5103d9a970"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("909b5647-f91f-47fb-a42f-356c2ac7c5e1"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9ff78698-5afa-4df9-938d-aef6a258e8dc"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a241bb24-d3d9-4c2b-a198-27dcd9d1cc5e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a45299bc-da7b-4185-8771-7b98a0534bc0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a686839a-a0e5-4e9f-b5ed-0d6314775965"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c2bb1c82-a3a0-465f-ba85-dc85765bb0fc"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("dba71bea-ddc1-465d-b251-eab178af94a9"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("df9b7f19-fd09-44da-b908-67c0474e015d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e148c21d-82b6-485b-b043-8c7e0d5fda61"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e4cf1b92-7d4e-4621-ab70-59754b9791e1"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e641234b-f32a-45c3-a159-a876edbc255e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f4216087-aff0-46d5-9a7c-12bacb9932ee"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c16af1e0-7f61-419f-8acc-fb4b15e4318b"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("1dcd06a7-4514-4ff4-80c2-548473666dc5"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("1e299c31-9d40-45bb-af99-3fd82da2b9e4"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("3966f769-98d3-4f12-990f-5a264895841a"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("48aeaced-d210-472f-b943-0a8382c35dfd"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("49191a39-bbd7-4037-b41c-5917d38eac98"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("4d84cc43-d2a3-461c-a858-197fb0a46bce"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("4d9fe801-f86f-432e-a8e5-6713d94c83a8"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6035e9c0-877a-4405-a17f-866f43ffb9fb"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6f7cea89-ef7e-48c3-9c49-ad6a106b2fcd"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("7b5bc1b5-399e-4f59-9d3f-7f0b172b97f9"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8a46056a-f52f-474a-a6db-46c295df51ab"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8eceb84b-a9a2-421f-bb00-f53eff640a4c"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("94400711-df2c-4f29-8d36-88c9b0bc45c7"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("9e8005f7-6117-44a0-8560-3b7536569e1b"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("b69e6456-9bd9-4c4b-a7d3-af942fee7ad6"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("c4582b56-dcb3-484d-85f3-23fcabe5595a"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("c4e519d2-c4c8-4559-99c7-920f9ecbfb22"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d483f3a1-736d-4f02-9e87-074323e21187"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e57ad47d-20e8-4a34-a32f-1a28ef1293e3"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("fc8705f9-bcca-4091-bed1-d96d1ffaece3"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("1ca50389-14c0-4889-af0d-19c9719446ea"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("2be7b9e6-fa10-4e2a-bf6b-a4c40afd877d"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("a03f9f3e-1099-4547-aece-84176886d3ff"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("3fcfdf20-96ab-4d0a-b30d-9576be3adf44"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("82be72cb-94be-4925-9cdc-8a6a8f8a2e53"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("cdc934bd-068b-40e0-bcb2-8dfee5600ce3"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("7213ab9a-a7f4-491f-a68b-88828371d585"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("b137dbde-2841-4526-92bc-75b96a366483"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("bba18741-00ee-4cc2-8137-b6685297c661"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("ce9783b3-18a1-488f-be5f-820706b9f4ec"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("d22765e6-b08c-4dee-9ecc-e85e77cc57f5"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("ccc38afa-76fd-4457-9e89-15665658b712"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("99d23a14-818a-4ed1-967c-e91544f339c7"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("02515850-3ecb-41fc-b635-8cd4cd219c5d"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("28ad1948-96c3-4d9d-b31a-69bd720109e2"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("55523df1-06fe-4474-a1b6-651bd9b5bcbf"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("147e2b16-e16f-4047-a9de-a71dc920a6b0"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("f4aec305-adda-4758-93c1-be1f4bf60a77"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("04fc1c4c-53ed-480f-9adc-16e284d7b2db"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("3b33718c-3a38-484c-b67a-40f281be820a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("07342c23-0438-402d-bfb7-5bbd63266743"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0c1c5a30-8a7c-4a98-9db8-c4031bfdceec"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0d17868c-1d2e-4d89-b66b-50cb692a7048"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0fb7524a-76a4-43ef-81b3-8bd8dfb3db65"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("130eb1ad-2f89-4456-8167-c273eb413e79"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("14b80d46-c33b-4540-b063-d97096d38e71"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("18fbebe1-36dc-4111-ac80-9cf513ab4c2f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1ae82026-0d10-4950-b5e5-adfdc4bdb54c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1dd1df71-ff4f-4e75-86ad-98a45a41ad34"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2042d12b-f303-4039-943d-130ea14f0749"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("204bd57f-8cca-44ce-962e-6be097fec7f0"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("21e6fe6d-5cdf-4f4f-afef-b86e72354e14"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("22ffc8d2-7eaa-449b-ae4f-296b18867c3b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("23c6b61a-ce3e-44da-90d0-8428d8ab5ab6"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2980fef6-79d7-4b3a-989b-b5eb8a924ab9"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2cf55d4c-d100-4af9-bdaa-24dea8709582"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2dccba32-a303-47cc-9d6e-8585003f21ed"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2e6c2c28-285d-4593-9452-7305cf715c88"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("30e27f31-1a6b-4078-a1f7-7de58f4cb94f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("31114679-be51-40ff-ba14-72e6eae6a714"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("332dcd69-a738-49fd-b44a-d5921c132c5a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("34f6e22c-8d43-4976-95fb-7ccd0f989ca3"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("36c4447f-eb59-4949-9e47-8cb885e98e86"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3a112c4a-0019-4d81-8085-b33bc47bb41f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3b73a35d-8d99-45ac-a332-37423cc031c4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4096c079-e60f-4182-b9c3-2badedbe0e5c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4181f346-8cfe-4b1a-9f88-7b2e29feb0ea"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("42b6b4ba-889a-4283-9d1f-71415678c83f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4b92d7c1-751a-4713-926c-4cb70920f122"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4d7f8b46-b2f1-4165-a4f7-452c815422bb"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("54c39789-d98a-4306-be73-99785fe48018"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("555e986d-ba10-4675-bf4d-8a8d49808831"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5a1b2a0f-0aac-4b1b-ac00-eb63a41fcc2f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6074996a-1d9c-4f88-b02a-6db504264134"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("63aafca3-a7aa-429f-8788-6f56151b7e2e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("68b497dc-1fe8-4b2c-a317-a2a6e74f2861"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6a149340-44d6-41da-b4cd-7e88a8c482b9"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6e5b5fec-5a4b-4ab4-bebd-fe27ea5fe871"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6f4e6e0d-d213-4dc4-8340-2c996fb8a45d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7029a075-f91c-4b21-910c-b654189fc9b1"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("75456d96-4ca9-4390-8a31-f08b4f262bd4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7c9ff6ac-72f1-4fe6-97d9-5f189ba13891"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("806a1b17-ad6b-4b63-80d0-3f2a3b3a01ed"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("831ae595-a978-4786-8ad7-c36c243e4174"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("83227165-4ceb-41b1-8d02-7bea422ef041"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8351f8fd-1ea0-4d89-aade-955ec2b3e6b5"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("86cfd61f-b5e3-4121-aeb2-c83b8befff7d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8a4ee4e9-ee9c-45a3-96f2-3ba8303c489e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8acad94b-4c2d-45d0-bf5e-0a1f8a67ba35"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8f2f1adb-0787-4552-8943-e40c15a91e17"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8f779497-407a-4f0c-b943-0e2c32e0d4d7"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9182e264-af2e-4d5c-8413-1145b60f43d2"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("96b09f4e-754f-4c8d-848e-77e9355aa239"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a18a2d00-f76b-4e1f-9bee-b3c4a8dc5f06"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a22f993e-caf9-4eea-8974-a0822299239d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a4eb9932-7cf7-475a-8ee4-5102fa9a4543"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a57de69c-102b-49a4-bcf0-9a55a585ed46"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("aa8d1b22-b704-4463-9c42-5fea1eb09e22"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ab3b06f9-28d1-4c25-956b-15eb53385fc3"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ae50ac19-9ae2-469b-b6c1-14dfa6497ca5"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b1bd5ea1-eaba-439f-90d6-586bc4b7055b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b1df3d5a-e735-47bd-90f4-2cfb13f6593a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b488a773-3914-4a01-952d-2a663c36cb2b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b55add9f-a778-4857-bb64-e2f755baa4e2"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b9da4171-6723-4b7a-876e-22e4237e7d66"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("bc942eb6-6475-4175-9d7b-0a29f2dc72ea"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c0f319d5-fdfa-4830-ac69-b4ad9ad08189"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c4567922-7168-49d6-ba38-36b6d2da747e"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c548744e-d02e-44eb-b046-bf005f492399"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c550c0f9-c7ca-4982-bd67-94b2d5e2ce05"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c5a3f78e-232e-41cb-8329-bbf070dbeb02"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("cc153f14-d1be-4f82-a0af-6ea284535966"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("cc6a7f2c-57e9-4d78-9f53-02b626abebd3"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ce704bc0-af89-4584-82dc-9185ad9dd003"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d1b7be41-fb0c-4f2e-bb44-26fc606aebc9"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d1ebe892-704c-4897-b821-bec5c12f5575"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d357fcb1-d420-4944-9d5d-a2e7717e8e01"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d49284f0-5fee-4f3c-9acd-c2e2505f2ce2"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d4ff0385-bbf5-432a-ab4d-38bb83b1a7f6"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d5610994-649b-4b65-ba39-7db041601de0"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d878879b-4880-4bc4-b7cd-d7a18ec21971"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("daf3944f-8b19-4930-97ab-cb6a2df40d1f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("de2279bc-6968-4444-ac1d-1af31dd69d4b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e3c45686-35e5-4e47-a258-0e355d6a5c8d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e461591a-0c79-421a-8a57-dfa48300c8c4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e55c161c-01f6-4edf-83a2-7486d97b6829"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e63128a2-69d4-4715-90bf-59d7a0fc9067"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e8183f0d-52f7-4724-9e2f-93dc6906962a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ed714054-556a-44ec-ba94-41bbd196ac84"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ef83d3cb-5213-4fb9-a1ae-1b8db16f1009"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("efc4c871-4056-4371-8828-d42c71586309"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f2ee1ed8-2474-4f9e-9084-c761710a3c1c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f3072bee-de37-4d24-abf8-8d1f52b1c9a5"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("f5126dda-2737-49cb-90fa-fc18bd6e1cc4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("fdffab77-3fed-4e4f-b26d-4380985b4315"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("fe7d0d94-0dc0-41ab-948a-4077eabba11f"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ff966dfa-bcdc-4e60-9e1d-cbdfdc4c1dba"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6341693b-e2e5-494d-99d8-7053f23970fe"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("373fac72-f37c-4ca0-9375-0ece84be5d68"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("4ce0d8df-e069-4eab-afb5-e6c526910f1a"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("582d36b5-c360-4176-8d6e-88c2c6329ce4"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("3e04ef1c-e57b-4031-a5bc-531805b40a98"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("a1d76eaf-9dd9-492e-b07f-4776dff0a2d6"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("49678ba6-ba3a-4316-91fc-d75da91914cf"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6f44b979-c187-4921-9230-ba626acaaee0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b3cd5d3f-a171-41e9-b78b-685448cd30f6"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("efc2be35-7d3f-401f-9204-eb74a1177c70"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("365754c9-82de-4000-9da7-c2a783fac5cf"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("1360287c-3065-479d-a49f-b723b0554e08"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("fd4e3761-13df-4be4-9d4b-eb6051536544"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("763a5136-664a-4b58-9d8c-47a4058c2dee"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("c687943e-5cb3-4b4b-953c-a4bd0c238114"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c88d2964-10a1-488a-b9d6-9fb7ae6f47af"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("26136eae-8e18-4f32-af76-1563573d0d66"));

            migrationBuilder.DropColumn(
                name: "League",
                table: "tblPlayers");

            migrationBuilder.DropColumn(
                name: "PendingLeague",
                table: "tblPlayers");

            migrationBuilder.DropColumn(
                name: "PendingLeagueEffectiveDateUtc",
                table: "tblPlayers");

            migrationBuilder.DropColumn(
                name: "League",
                table: "tblAgeZipBrackets");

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

            migrationBuilder.CreateIndex(
                name: "IX_tblAgeZipBrackets_AgeBracketId",
                table: "tblAgeZipBrackets",
                column: "AgeBracketId");
        }
    }
}
