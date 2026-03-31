using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NonoRivals.PL.Migrations
{
    /// <inheritdoc />
    public partial class BLModelEdit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCells_tblGrids_GridId",
                table: "tblCells");

            migrationBuilder.DropForeignKey(
                name: "FK_tblClues_tblGrids_tblGridId",
                table: "tblClues");

            migrationBuilder.DropForeignKey(
                name: "FK_tblPrizeSplits_tblTournaments_tblTournamentId",
                table: "tblPrizeSplits");

            migrationBuilder.DropIndex(
                name: "IX_tblPrizeSplits_tblTournamentId",
                table: "tblPrizeSplits");

            migrationBuilder.DropIndex(
                name: "IX_tblClues_tblGridId",
                table: "tblClues");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblCells",
                table: "tblCells");

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0dbc94d6-ba35-4489-98cb-a72378db4dd2"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("12de37f9-933d-41cc-9324-b86efb8c8dcf"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("187b2223-b1e7-46e8-9a47-168da75e3696"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("20e56bb3-2861-4fbe-9fb4-8aac856a3f33"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("279ecc97-6a6c-4f1b-9658-caf796b5ff96"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2c446e75-f062-412a-a10c-50d635dc3d59"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("38c2fdcb-4bca-402d-806c-ae370d8fcc3a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("489691e4-1894-429e-ad64-6d0d929decc3"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("65041b70-20b5-4658-853a-b8940b23ed9e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("694a7ced-6998-4930-8792-94e3baed27ff"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("73f4d5ef-2922-482a-8b0d-48e880f0fcf2"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7c3f74f5-4411-4cc4-993f-c5e10016212e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("862d0d1a-72c6-45ae-92c9-59db71763b49"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8ccb1b70-f423-4736-9fce-b4fa2ab3d8a2"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("90690e2c-c2a7-4d66-89b4-aafe86ac93f5"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("91bd2592-7b35-4549-bb6c-f2363f2a72cd"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a64c1841-4445-4441-8ad1-5f4a3d09b857"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c405a449-1451-47f7-9cc4-fef505c09516"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c974d39b-93a8-4b77-8107-f5dc8b5b6bfa"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e9029089-d900-466b-8c51-d5d7424e8072"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("013c6f12-1b33-4ded-9594-411848319ced"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("014851da-e658-46f4-81cd-14ef245d12ec"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("024612fd-e832-4ea8-938c-35cdfd1200e5"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("03dc8a50-ebe8-40de-8c0e-04bc619b8e7b"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("05b126fb-a779-4868-b424-b5841abad79b"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("065b4066-55d9-4bba-89ee-c832c83103e5"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("0705e747-95f2-47e3-8c43-30664d757c2c"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("0a19e1af-7345-4feb-bf1f-79c479f13be8"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("0b084613-da25-4292-a290-48bdbc028116"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("0c3b3316-cf25-43bb-b8a9-c2fa8c4a5dbc"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("0d3fe2a0-bfb8-47d2-8ebe-9441b11eba33"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("123335ed-e2dd-4998-9359-11475675f63d"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("15ede2b6-3550-4a9b-a186-50d7ab5c1cb2"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("18c33c88-194a-4afa-9800-54a007997815"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("1dc80211-61ee-4f31-9173-f7f2e172c71d"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("226ce15a-bc7a-4fb2-b6ca-d8d72bb4b06a"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("241b82da-39bd-4307-bf2a-c5a628850a03"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("25e30c6d-d9c7-43cb-9b14-21ab12483dfa"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("27fd5b5d-f531-42a9-ae0f-decc1a28e86f"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("2aa25586-7f10-4620-b8b9-60d3fa6c050e"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("3783bc21-d046-4eed-8fb4-8d802bd9e556"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("3811d37e-2bef-412e-888d-95295934766c"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("41ed769d-5ce5-4e12-a792-5c6c58cd9ae1"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("42f4686e-6dd9-4239-9ccd-fa533c3d17ab"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("45986ab1-92b9-44fc-bc48-102a05dd1f95"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("460213c1-4737-436e-be81-8814ee4d2978"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("49919e70-6bc0-4441-bd2d-276d6ceb9495"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("4fde6245-8b32-440a-9f72-5a8d8a03ec17"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("5ae1911f-4b0b-4856-815a-e88dfcf906fc"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("5b752eec-2741-4f76-aed6-eb4924a2d773"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("5c1c8987-a484-497e-84cf-1a64fd62acfe"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("5e72edb7-5000-47d3-affc-8747c43fb147"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("60cbef23-1202-4de5-bcf3-fc0eafd06025"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("6609443a-fa48-4e57-b330-319d3ffe943d"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("67039aa6-e0ab-4ff4-8ee7-37ee0eaf352e"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("6acc66c3-5570-49d4-a1af-c8ebe0c24483"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("7071bda4-6d9b-4f36-abf1-d0fd8b98f33f"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("709fdf4d-616e-4057-858e-e71ecdd24140"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("73c068ae-5518-4843-b7c1-744498b2ca6f"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("7555ee06-c7c1-4c36-a820-1b0906f1a972"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("771013aa-726c-47c4-b25f-8631a270e73d"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("7739883c-1000-422a-be38-6db9d1f784ac"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("7d89b61a-6710-4d1d-9408-51ebdb449ab1"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("84553f9e-9d6f-4c57-9a62-fc6bbf62a7e0"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("8606772d-f58c-4fc1-9209-7150e8aac05a"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("863f71f0-60d3-486e-ab64-2b0b8756cb88"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("87f4675e-245f-466d-b1ca-d019b5ee8155"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("8b81b307-c0ed-4820-8f03-fe71f3d8f0a1"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("8b9db429-9bd2-4242-a416-34f5f8759a39"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("8d0b999f-c176-4ab9-81e7-08becd8f864c"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("8e15f9d1-c768-4169-bb56-20e0dfce51a9"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("8e489848-13f6-42d7-a39f-361768688d32"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("908720fa-9777-4915-88bc-5b18de212d8e"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("91de1689-d9f4-4886-adfc-9c00058318f6"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("91f8f5a6-147b-450c-95b0-bf8192699435"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("92834efd-1df2-4206-a4b9-c4c1ecb8d281"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("9465e90b-50ae-4aea-8697-30160fc6c0e9"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("988b4d00-4381-41fc-9f2e-54b5b9bda08a"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("996b9852-ab56-4c3b-af3b-42bdddd053b3"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("9b7241ef-8d01-49d5-aca9-24755ccf4054"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("9df54abf-da54-485f-8a32-03cd5c2ef0fd"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("9fb621ca-8678-4faf-a0f0-4421e6795c86"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("a41fbe7c-dd9c-4020-9fcd-5005719ac15f"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("a4a8510a-cfad-4a4b-bc43-4f7a6ddb0f0e"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("a5a1ff12-3249-4cd9-a02d-4ecd081fdbe0"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("aa63b468-e1f5-4a19-97c5-a924f3caf96c"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("ac74906b-5671-479a-818e-6ff138c4a560"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("ad2e0a0e-81ad-471e-8729-dd83ec4f7a73"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("ae348de1-f5c7-4244-b624-d0ab76134672"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("ae687247-77b3-48c6-8608-d1a78e5ce059"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("b0ffbe23-3868-4767-acdb-c1a77495907a"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("b34b7c10-1a17-4754-bb0f-7967f554120c"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("b8d832fd-53cf-47a1-a718-4a56f69e52e1"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("bad0f84e-d640-4678-ad9a-418e4570de62"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("bb80983f-dc0a-4e69-8611-8db3cc722be3"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("bd12ba9c-e7a1-464b-9ea1-0e0cf5ce2d8b"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("be0de0d0-08d5-45bf-9947-e1a944871971"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("be42beab-c5e8-46fe-b337-eaa011107e2b"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("bef2efcb-7c92-4dd5-a162-cb588cdc87f4"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("c0924e5e-5944-49e7-ac31-e470cd173573"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("c2189046-4b64-46d2-b6db-6d673dea8b6e"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("c5123172-e868-4bed-ae13-28049b492451"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("cd3638e8-62d9-4150-827b-5e6b9d13c7f0"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("d037ace1-3029-4f27-a2e2-ef1dfe2032d4"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("d174fd80-aa7a-44aa-85a5-aab217654121"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("d67f8dc5-d40a-4c3a-888b-e8af1f243581"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("da90b047-199a-4395-bcc0-fe3b59bbeed6"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("deed6816-a2b2-4b00-96d4-f307f72e3fd2"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("df48820c-da4a-4918-b520-c6620b396653"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("e54f594a-b6b3-4421-8536-cc550c77bbb7"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("e7613313-9ca5-4314-adbb-2ab6f89edb5b"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("e8c080e2-9ad3-4cc0-a48e-a49b2b35dacd"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("e98f072e-b30c-48bf-a8b0-a6cb8e340db5"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("efdc8765-793f-4ca1-91d5-637f399b7575"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("f2460718-66fb-408d-ae9c-582c658edcf0"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("f95d35c3-6b3b-46c3-bc2b-74deb9a30f0a"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("f9632ef8-ba02-4fba-998b-f86af7be5adf"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("fa8f7560-8a6d-4d04-9517-02b3ab584508"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("fc6ec2ae-d90a-4a6b-b4b6-a39f989db6c0"));

            migrationBuilder.DeleteData(
                table: "tblCells",
                keyColumn: "Id",
                keyColumnType: "uniqueidentifier",
                keyValue: new Guid("fd73f55e-b18e-4988-a5aa-934bd3328618"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("00bc4336-c4c3-4366-a5db-296754e46045"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("074bd093-378c-4665-a2b9-b364f78d8884"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("0d5f259a-998d-4d41-ba9f-09c142c5e545"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("198c42a0-9b71-41f7-991b-9c1958aa5fc9"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("40bac0ab-99c6-4a81-b076-59a442e4f0b9"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6e96c9f7-6ad7-4c79-a534-e577ec2cfbe8"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("8e10c5c5-d783-4e52-900e-80ae19122ba5"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("a5653c76-3b3b-4d2e-9657-eba5ae069857"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("a5e2ad96-b079-4df4-8b42-8bfc0db07bdf"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("a6250255-67f6-44d9-96fd-dece5efc9bed"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("a8561266-c6e5-4546-b1e8-1cef8ee40c8d"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("b5781379-ed42-4e85-9d70-789019fbb724"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("b8dba180-7aa4-40f1-8d6a-4c42a769da14"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("cb634d68-3a32-4f47-9740-ab1b21334b3d"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d88ce9ec-2d78-4b90-b9d0-1a69fa9b97b2"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("d9dec7be-929f-4e6f-a509-2f2e463c0fb6"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e3e0832e-0859-4b22-83f3-70469ecb01dd"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("ecfa3703-085c-492d-852b-63c4f3a6390f"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("f46d952b-ab57-4cd9-beb9-a7826e856fb9"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("f9b733c6-33fa-4cea-9d0e-36e24f377776"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("80e35d46-bf7f-494b-9bb2-c5228bc3e928"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("4a15b721-cff5-4a9e-8e98-43e5a1b8e4c6"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("ef3c9fae-50c5-485a-96db-9d5ec38424db"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("0837edbd-1a88-4d0f-8419-b5ebb69da592"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("a1e1c033-78a2-481c-9f41-e3e8fe65cf4e"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("adc6ff6b-4e28-4864-98c6-70275e2552a7"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("b1c6beac-2d76-44ef-8e04-c1842d1f3ab2"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("21aa6b44-0221-4920-97df-8ff60b7bddb3"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("3823947c-6d2a-4327-a9cf-33d43ea322e6"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("5b0569c4-8a21-40e1-b563-c6d90017c48c"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("611f7b86-f2b8-44d8-90c8-be98009ebd48"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("7a323cd9-a50d-4e29-a2f6-7414b42e47d2"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("221625f7-b887-4e15-a025-8707f07450a8"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("003ccf20-fa34-4506-8b77-083b912743c4"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("a8133aba-3c1f-47de-8cd0-f9db5673d8ed"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("c0f2c724-dc94-432b-8ee3-648e163c5da7"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("147d5fff-9727-431a-a250-9a15c5de9b4f"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("8288671b-d239-4bfb-9743-9cd3004b0e27"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("7215a6b2-36b0-4b62-bfac-3df1720fe33d"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("f2034260-c8f8-4343-8993-663e1972042d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5fd0d6ef-6168-477f-ac47-91ec30f889bf"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("66a65ae0-100b-4cad-b649-7967e42afd2b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6ad674eb-e871-4a17-8d02-a3a44868cc58"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6ed7ebda-16af-4aa3-9b9b-8a7affe3fb4d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8eefc0ce-0f0b-45ef-a1e6-bd20e2093995"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9b72a700-f1bb-4a55-b39c-dbe474573408"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a1617296-3f61-452b-8cee-4f32c11d36b8"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e06e1047-f6f1-4a45-8c99-f4b14915fd98"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e85f2a56-ddd9-4e56-933a-b3ef9e2b2722"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c636a70d-67c1-4326-a657-d3406aba0b4a"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("04fe3c5d-08f6-4cad-bbfc-baf3dd085eb1"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("42df77b4-bed6-4f42-a3d1-e76a94e65a0d"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("50620a0e-03fc-4d48-9e65-4e55843745c1"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("29962416-9cad-499c-a2b0-e4af25a0c424"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("c120844a-ad68-49ec-a1b7-771b0fc22ac8"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("143d9ea8-76ae-483c-b41c-2816aaf68dd1"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("77be555c-15f9-44cc-bcf0-51a2998ae189"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3e8bb48b-e30b-4ad2-b3e9-f1e62095ac84"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b94102bd-3f56-4d4f-9bdc-4ec37b658564"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("b4141654-53af-47a7-be40-281d261fc9ae"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("6f4a2796-c85d-40c9-a034-f65c2d7505a8"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c198129f-0b1c-4935-a945-9bb5e3704c0e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("853f77b9-5064-47f4-be4d-785de46df478"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("40bc6fac-f6f5-4cac-bb30-56d993dce755"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8a581af9-38ec-48f2-af41-6020714418bf"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3144e4a6-35e3-479e-8d48-ffd277cc674e"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e25967e4-4c2f-44e1-b193-4db4b7cc17e6"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1df04420-19d0-4bc9-a497-388cdd28985c"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("1ddb181a-7794-46ce-a29a-f40a8477a67a"));

            migrationBuilder.DropColumn(
                name: "PlayerIds",
                table: "tblTournaments");

            migrationBuilder.DropColumn(
                name: "PrizeSplitId",
                table: "tblTournaments");

            migrationBuilder.DropColumn(
                name: "tblTournamentId",
                table: "tblPrizeSplits");

            migrationBuilder.DropColumn(
                name: "tblGridId",
                table: "tblClues");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "tblCells");

            migrationBuilder.RenameTable(
                name: "tblCells",
                newName: "tblCell");

            migrationBuilder.RenameColumn(
                name: "value",
                table: "tblCell",
                newName: "Value");

            migrationBuilder.RenameIndex(
                name: "IX_tblCells_GridId_Row_Column",
                table: "tblCell",
                newName: "IX_tblCell_GridId_Row_Column");

            migrationBuilder.AlterColumn<string>(
                name: "Values",
                table: "tblClues",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "ClueType",
                table: "tblClues",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblCell",
                table: "tblCell",
                columns: new[] { "GridId", "Row", "Column" });

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("0aa66c8f-3651-4f93-b759-f413672c0724"), 4, 0, "0-4" },
                    { new Guid("0dc522ba-a38c-44ab-9666-61c050eb8d12"), 8, 5, "5-8" },
                    { new Guid("124cc7bb-7d99-4026-870a-15765d1e8d0c"), 24, 21, "21-24" },
                    { new Guid("2c59c6f7-5518-4bef-95df-facdbc2c5145"), 96, 93, "93-96" },
                    { new Guid("2d9f8220-7cc1-42af-8c68-2d98287e54b9"), 36, 33, "33-36" },
                    { new Guid("3621ac63-6de6-484a-a5a4-6ada3c6f0198"), 20, 17, "17-20" },
                    { new Guid("3798e85b-a882-4b15-9e0c-ddb8edd3d086"), 56, 53, "53-56" },
                    { new Guid("3904e93b-65b8-4438-b84e-b0687657ac27"), 68, 65, "65-68" },
                    { new Guid("43ebdfd0-43f4-420b-a712-cd7981d7a62e"), 88, 85, "85-88" },
                    { new Guid("4b69db93-2a26-440a-8cca-9c89451d4735"), 48, 45, "45-48" },
                    { new Guid("4f49ccd5-5786-49f0-abc9-48cb92293259"), 80, 77, "77-80" },
                    { new Guid("5ecfc006-38bf-4eae-af04-8746a5b76855"), 100, 97, "97-100" },
                    { new Guid("6e1427a7-0f26-46bd-876c-1405bafddc70"), 64, 61, "61-64" },
                    { new Guid("760145c5-950a-43ed-a5f3-8e1cfc750151"), 52, 49, "49-52" },
                    { new Guid("7be2f61e-41c4-41ad-b3ee-aecd31e6433f"), 76, 73, "73-76" },
                    { new Guid("8151575d-5682-43d6-b2ab-ca5bf630ef12"), 28, 25, "25-28" },
                    { new Guid("ab070929-4490-4fa2-b612-71608d2e8a8a"), 44, 41, "41-44" },
                    { new Guid("aeeadb18-b7ea-42df-a5ea-1538da3d382d"), 92, 89, "89-92" },
                    { new Guid("b7e0dc30-c07f-4ed9-9057-af724617cab3"), 32, 29, "29-32" },
                    { new Guid("ba581644-48f1-4d38-b5d1-3e2597e3eca3"), 84, 81, "81-84" },
                    { new Guid("ce167ee6-0392-429c-8923-c99aec51ad16"), 12, 9, "9-12" },
                    { new Guid("d3e901a1-7e08-48a9-ae8f-ff45c1a84735"), 40, 37, "37-40" },
                    { new Guid("d709eb9f-e98b-4285-8c61-55adbe3eceb8"), 72, 69, "69-72" },
                    { new Guid("e2391ff0-6300-4502-a774-44f7e89867fe"), 60, 57, "57-60" },
                    { new Guid("e690b5ad-ece6-4a54-9b32-eead979194c9"), 16, 13, "13-16" }
                });

            migrationBuilder.InsertData(
                table: "tblDifficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("35d810c6-7459-4851-8a56-58040e924aea"), "Hard" },
                    { new Guid("682d135d-531f-42bc-a763-dea5fc1a3473"), "Easy" },
                    { new Guid("87299a06-49ef-4aec-bb73-6aab2e10b804"), "Medium" },
                    { new Guid("9ece5c03-1309-4a4d-9773-5abe41647b61"), "Practice" }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("00044c45-67b6-4041-9ac5-1385c67d027c"), "Cancelled" },
                    { new Guid("5ab8b956-229f-48fd-ba0a-b7e7ec4c8ca9"), "Suspended" },
                    { new Guid("9edddd65-0a5a-43ff-9bbd-6225c879061d"), "Active" },
                    { new Guid("a7db21cc-ccef-47b3-b63c-14ef00532647"), "HoldingForTournament" },
                    { new Guid("dffdf07e-0774-416a-b257-844ec537f44a"), "Inactive" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("1ef66505-f422-4782-8c24-094b4362f80a"), "Active" },
                    { new Guid("34c7762e-12d3-418f-b52e-feee728fcb9a"), "Completed" },
                    { new Guid("a0e005e5-da23-4da7-916c-4ef5248a5725"), "Open" },
                    { new Guid("ff85f210-2166-4ec8-85f2-dcc229dc254f"), "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("045c1e94-7cbe-425d-b5d8-33b138e2b1ca"), "11000-11099", 11099, 11000 },
                    { new Guid("16186497-4e39-4b6a-92bc-11b754214905"), "10300-10399", 10399, 10300 },
                    { new Guid("3150260e-5b21-4bf9-b82b-e877e2e4238c"), "10000-10099", 10099, 10000 },
                    { new Guid("36a4c96b-dbfb-454b-98c3-0c4b56785e7b"), "10500-10599", 10599, 10500 },
                    { new Guid("7295b887-15b6-403c-9455-2629fac2fb3d"), "10400-10499", 10499, 10400 },
                    { new Guid("833ddda3-a24f-4f08-a550-0dd06ea3c082"), "10200-10299", 10299, 10200 },
                    { new Guid("8a7f383f-5219-4aec-ab31-ad439699f4c0"), "10800-10899", 10899, 10800 },
                    { new Guid("9e52a915-ca38-4861-8dc5-fa815a9fb9e0"), "10100-10199", 10199, 10100 },
                    { new Guid("a470b16b-2a8c-4a5c-b73e-72cca3aaa443"), "10600-10699", 10699, 10600 },
                    { new Guid("c5bcd54e-c580-4c96-a887-e4cb1da499b4"), "10700-10799", 10799, 10700 },
                    { new Guid("d4ab722c-48c2-415f-934f-c903c6e1d290"), "11100-11199", 11199, 11100 },
                    { new Guid("eb580a76-c0a9-4b6a-a30a-86a15342672b"), "10900-10999", 10999, 10900 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("84f6420a-ab54-4c13-b307-c11094a19cfc"), new Guid("0dc522ba-a38c-44ab-9666-61c050eb8d12"), new Guid("3150260e-5b21-4bf9-b82b-e877e2e4238c") },
                    { new Guid("eb77e58d-dd58-43bb-8a75-3845ab8f002e"), new Guid("ce167ee6-0392-429c-8923-c99aec51ad16"), new Guid("833ddda3-a24f-4f08-a550-0dd06ea3c082") },
                    { new Guid("ff08db8d-c056-40a0-ba55-d2c66b5f8f93"), new Guid("e690b5ad-ece6-4a54-9b32-eead979194c9"), new Guid("9e52a915-ca38-4861-8dc5-fa815a9fb9e0") }
                });

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("1e033c27-7a94-4ea9-add9-ef9d25368064"), new Guid("87299a06-49ef-4aec-bb73-6aab2e10b804") },
                    { new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), new Guid("9ece5c03-1309-4a4d-9773-5abe41647b61") },
                    { new Guid("958b1aca-78c6-4d09-99bc-c0bbb0296ae0"), new Guid("682d135d-531f-42bc-a763-dea5fc1a3473") }
                });

            migrationBuilder.InsertData(
                table: "tblCell",
                columns: new[] { "Column", "GridId", "Row", "Value" },
                values: new object[,]
                {
                    { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, 1 },
                    { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, 0 },
                    { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, 0 },
                    { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, 0 },
                    { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, 0 },
                    { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, 0 },
                    { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, 0 },
                    { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, 0 },
                    { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, 0 },
                    { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, 0 },
                    { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, 0 },
                    { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, 1 },
                    { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, 0 },
                    { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, 0 },
                    { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, 0 },
                    { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, 0 },
                    { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, 0 },
                    { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, 0 },
                    { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, 0 },
                    { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, 0 },
                    { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, 0 },
                    { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, 0 },
                    { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, 1 },
                    { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, 0 },
                    { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, 0 },
                    { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, 0 },
                    { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, 0 },
                    { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, 0 },
                    { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, 0 },
                    { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, 0 },
                    { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, 0 },
                    { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, 0 },
                    { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, 0 },
                    { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, 1 },
                    { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, 0 },
                    { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, 0 },
                    { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, 0 },
                    { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, 0 },
                    { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, 0 },
                    { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, 0 },
                    { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, 0 },
                    { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, 0 },
                    { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, 0 },
                    { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, 0 },
                    { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, 1 },
                    { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, 0 },
                    { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, 0 },
                    { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, 0 },
                    { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, 0 },
                    { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, 0 },
                    { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, 0 },
                    { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, 0 },
                    { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, 0 },
                    { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, 0 },
                    { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, 0 },
                    { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, 1 },
                    { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, 0 },
                    { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, 0 },
                    { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, 0 },
                    { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, 0 },
                    { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, 0 },
                    { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, 0 },
                    { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, 0 },
                    { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, 0 },
                    { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, 0 },
                    { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, 0 },
                    { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, 1 },
                    { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, 0 },
                    { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, 0 },
                    { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, 0 },
                    { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, 0 },
                    { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, 0 },
                    { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, 0 },
                    { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, 0 },
                    { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, 0 },
                    { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, 0 },
                    { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, 0 },
                    { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, 1 },
                    { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, 0 },
                    { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, 0 },
                    { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, 0 },
                    { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, 0 },
                    { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, 0 },
                    { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, 0 },
                    { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, 0 },
                    { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, 0 },
                    { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, 0 },
                    { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, 0 },
                    { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, 1 },
                    { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, 0 },
                    { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, 0 },
                    { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, 0 },
                    { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, 0 },
                    { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, 0 },
                    { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, 0 },
                    { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, 0 },
                    { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, 0 },
                    { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, 0 },
                    { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, 0 },
                    { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values" },
                values: new object[,]
                {
                    { new Guid("0198821f-5e41-42e2-94e5-c20f9f1b87f4"), 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, "1" },
                    { new Guid("246c7651-45b7-43c5-bbb8-372a7bd8e3da"), 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, "1" },
                    { new Guid("24c589ef-bdb2-4990-9e46-325bc92ba4db"), 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, "1" },
                    { new Guid("2f3047f0-59a3-4ed3-a6bf-5183a8ba60d1"), 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, "1" },
                    { new Guid("325b02e8-ac91-4c22-8f98-8a775ab39c37"), 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, "1" },
                    { new Guid("39861485-d21f-40b9-93c2-929a1bf14a92"), 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, "1" },
                    { new Guid("45fb4063-8b99-4aff-9af3-127c09a1d4b5"), 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, "1" },
                    { new Guid("4a84dbdc-c482-4341-8ca3-4159085fde45"), 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, "1" },
                    { new Guid("59ca1efa-e2cd-41f5-af07-5d32e493c0a4"), 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, "1" },
                    { new Guid("5f3a8bad-369e-499e-81dc-ce3f09965c23"), 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3, "1" },
                    { new Guid("6af8cf43-c180-424a-8d32-91e8fd298557"), 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5, "1" },
                    { new Guid("7a7264d9-76d3-4456-b3c8-756342b43563"), 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9, "1" },
                    { new Guid("7a82cad3-980b-4963-bdc9-8ed40f91b1ff"), 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7, "1" },
                    { new Guid("7fcc73b8-4954-4fae-b464-dbc7db84cffb"), 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6, "1" },
                    { new Guid("938edb38-ed0f-4e5f-ba29-1cbc5dbc6066"), 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0, "1" },
                    { new Guid("96dd09fa-fe51-495e-8f3f-cd68f3e13791"), 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, "1" },
                    { new Guid("9f575f69-44f2-4cb5-ba84-62a2be8a16d8"), 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4, "1" },
                    { new Guid("b0dcd067-af39-47bc-85e2-f7a84aeb5fcb"), 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8, "1" },
                    { new Guid("e39d1a5b-7c50-4ddb-a064-c0f2b5d36e2b"), 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2, "1" },
                    { new Guid("e654680f-c6b4-45f9-990c-685dc23f4807"), 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1, "1" }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("5077d141-fa5a-4dfb-81d7-a81d7970fbd0"), 15, new Guid("e690b5ad-ece6-4a54-9b32-eead979194c9"), new Guid("84f6420a-ab54-4c13-b307-c11094a19cfc"), new DateOnly(2010, 5, 1), 90, "bravo@test.com", null, 1, null, "Bravo", 15000, new Guid("3150260e-5b21-4bf9-b82b-e877e2e4238c"), "hashed" },
                    { new Guid("a3b37e5c-67cb-47e9-9849-c905c0eff148"), 40, new Guid("124cc7bb-7d99-4026-870a-15765d1e8d0c"), new Guid("ff08db8d-c056-40a0-ba55-d2c66b5f8f93"), new DateOnly(1985, 10, 1), 120, "charlie@test.com", null, 2, null, "Charlie", 10001, new Guid("9e52a915-ca38-4861-8dc5-fa815a9fb9e0"), "hashed" },
                    { new Guid("f7cee1ff-d45e-487a-a114-cf58294c1cc2"), 26, new Guid("8151575d-5682-43d6-b2ab-ca5bf630ef12"), new Guid("eb77e58d-dd58-43bb-8a75-3845ab8f002e"), new DateOnly(2000, 1, 1), 150, "alpha@test.com", null, 4, null, "Alpha", 90210, new Guid("833ddda3-a24f-4f08-a550-0dd06ea3c082"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PoolValue", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("112de76e-46cf-405d-b8a6-6c7913b37e0b"), new Guid("84f6420a-ab54-4c13-b307-c11094a19cfc"), new DateTime(2026, 3, 24, 10, 47, 25, 705, DateTimeKind.Local).AddTicks(1030), new DateTime(2026, 4, 7, 10, 47, 25, 705, DateTimeKind.Local).AddTicks(1033), 10, 70m, new DateTime(2026, 3, 24, 10, 47, 25, 705, DateTimeKind.Local).AddTicks(1032), 0, new Guid("1ef66505-f422-4782-8c24-094b4362f80a") },
                    { new Guid("4e199274-c000-4aae-ad1a-2958e9c0b229"), new Guid("eb77e58d-dd58-43bb-8a75-3845ab8f002e"), new DateTime(2026, 3, 24, 10, 47, 25, 702, DateTimeKind.Local).AddTicks(6716), new DateTime(2026, 4, 7, 10, 47, 25, 705, DateTimeKind.Local).AddTicks(264), 10000000, 0m, new DateTime(2026, 3, 24, 10, 47, 25, 705, DateTimeKind.Local).AddTicks(3), 0, new Guid("1ef66505-f422-4782-8c24-094b4362f80a") },
                    { new Guid("7063d2df-1ed9-4c81-a0a3-8aea7a21ab8f"), new Guid("84f6420a-ab54-4c13-b307-c11094a19cfc"), new DateTime(2026, 3, 24, 10, 47, 25, 705, DateTimeKind.Local).AddTicks(1021), new DateTime(2026, 4, 7, 10, 47, 25, 705, DateTimeKind.Local).AddTicks(1027), 10, 70m, new DateTime(2026, 3, 24, 10, 47, 25, 705, DateTimeKind.Local).AddTicks(1026), 0, new Guid("1ef66505-f422-4782-8c24-094b4362f80a") }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId" },
                values: new object[,]
                {
                    { new Guid("25ac39fb-5f82-4cda-b2b0-890cd9fed871"), 10m, 2, new Guid("4e199274-c000-4aae-ad1a-2958e9c0b229") },
                    { new Guid("5420c755-0157-434e-81e6-2627f7ab8803"), 5m, 3, new Guid("4e199274-c000-4aae-ad1a-2958e9c0b229") },
                    { new Guid("c848378a-f77f-45bb-835e-d2fb51e447b5"), 45m, 1, new Guid("4e199274-c000-4aae-ad1a-2958e9c0b229") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "PlayerId" },
                values: new object[] { new Guid("3b9cf661-9459-4627-84cb-36b41b38212a"), new Guid("f7cee1ff-d45e-487a-a114-cf58294c1cc2") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("0f87272a-b661-4468-bbc7-5b190a9d06fc"), true, new DateTime(2026, 3, 24, 15, 47, 25, 733, DateTimeKind.Utc).AddTicks(9465), null, null, new Guid("f7cee1ff-d45e-487a-a114-cf58294c1cc2"), new DateTime(2026, 2, 24, 10, 47, 25, 734, DateTimeKind.Local).AddTicks(45), new Guid("9edddd65-0a5a-43ff-9bbd-6225c879061d") });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("5ecac545-a469-434d-957f-ca0397907b35"), 100.0, new DateTime(2026, 3, 24, 10, 47, 25, 731, DateTimeKind.Local).AddTicks(9609), 500.0, 20.0, new Guid("f7cee1ff-d45e-487a-a114-cf58294c1cc2") },
                    { new Guid("e57c54d6-ee5b-4933-a96f-6f6602b475b7"), 50.0, new DateTime(2026, 3, 24, 10, 47, 25, 731, DateTimeKind.Local).AddTicks(9876), 200.0, 10.0, new Guid("5077d141-fa5a-4dfb-81d7-a81d7970fbd0") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("248662de-5b80-4fc2-9e6a-810891d680b1"), new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), false, 0, 10, new Guid("3b9cf661-9459-4627-84cb-36b41b38212a") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("bf4350d9-e2eb-42df-a758-a7efff08b7e3"), false, new DateTime(2026, 3, 24, 10, 47, 25, 747, DateTimeKind.Local).AddTicks(9791), new Guid("f7cee1ff-d45e-487a-a114-cf58294c1cc2"), new Guid("248662de-5b80-4fc2-9e6a-810891d680b1"), new DateTime(2026, 3, 24, 10, 42, 25, 747, DateTimeKind.Local).AddTicks(9527) });

            migrationBuilder.AddForeignKey(
                name: "FK_tblCell_tblGrids_GridId",
                table: "tblCell",
                column: "GridId",
                principalTable: "tblGrids",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCell_tblGrids_GridId",
                table: "tblCell");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblCell",
                table: "tblCell");

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0aa66c8f-3651-4f93-b759-f413672c0724"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2c59c6f7-5518-4bef-95df-facdbc2c5145"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("2d9f8220-7cc1-42af-8c68-2d98287e54b9"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3621ac63-6de6-484a-a5a4-6ada3c6f0198"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3798e85b-a882-4b15-9e0c-ddb8edd3d086"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3904e93b-65b8-4438-b84e-b0687657ac27"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("43ebdfd0-43f4-420b-a712-cd7981d7a62e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4b69db93-2a26-440a-8cca-9c89451d4735"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("4f49ccd5-5786-49f0-abc9-48cb92293259"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("5ecfc006-38bf-4eae-af04-8746a5b76855"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("6e1427a7-0f26-46bd-876c-1405bafddc70"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("760145c5-950a-43ed-a5f3-8e1cfc750151"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7be2f61e-41c4-41ad-b3ee-aecd31e6433f"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ab070929-4490-4fa2-b612-71608d2e8a8a"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("aeeadb18-b7ea-42df-a5ea-1538da3d382d"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("b7e0dc30-c07f-4ed9-9057-af724617cab3"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ba581644-48f1-4d38-b5d1-3e2597e3eca3"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d3e901a1-7e08-48a9-ae8f-ff45c1a84735"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d709eb9f-e98b-4285-8c61-55adbe3eceb8"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e2391ff0-6300-4502-a774-44f7e89867fe"));

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 0 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 1 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 2 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 3 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 4 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 5 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 6 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 7 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 8 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 0, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 1, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 2, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 3, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 4, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 5, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 6, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 7, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 8, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblCell",
                keyColumns: new[] { "Column", "GridId", "Row" },
                keyValues: new object[] { 9, new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"), 9 });

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("0198821f-5e41-42e2-94e5-c20f9f1b87f4"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("246c7651-45b7-43c5-bbb8-372a7bd8e3da"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("24c589ef-bdb2-4990-9e46-325bc92ba4db"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("2f3047f0-59a3-4ed3-a6bf-5183a8ba60d1"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("325b02e8-ac91-4c22-8f98-8a775ab39c37"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("39861485-d21f-40b9-93c2-929a1bf14a92"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("45fb4063-8b99-4aff-9af3-127c09a1d4b5"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("4a84dbdc-c482-4341-8ca3-4159085fde45"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("59ca1efa-e2cd-41f5-af07-5d32e493c0a4"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("5f3a8bad-369e-499e-81dc-ce3f09965c23"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("6af8cf43-c180-424a-8d32-91e8fd298557"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("7a7264d9-76d3-4456-b3c8-756342b43563"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("7a82cad3-980b-4963-bdc9-8ed40f91b1ff"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("7fcc73b8-4954-4fae-b464-dbc7db84cffb"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("938edb38-ed0f-4e5f-ba29-1cbc5dbc6066"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("96dd09fa-fe51-495e-8f3f-cd68f3e13791"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("9f575f69-44f2-4cb5-ba84-62a2be8a16d8"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("b0dcd067-af39-47bc-85e2-f7a84aeb5fcb"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e39d1a5b-7c50-4ddb-a064-c0f2b5d36e2b"));

            migrationBuilder.DeleteData(
                table: "tblClues",
                keyColumn: "Id",
                keyValue: new Guid("e654680f-c6b4-45f9-990c-685dc23f4807"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("35d810c6-7459-4851-8a56-58040e924aea"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("1e033c27-7a94-4ea9-add9-ef9d25368064"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("958b1aca-78c6-4d09-99bc-c0bbb0296ae0"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("a3b37e5c-67cb-47e9-9849-c905c0eff148"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("25ac39fb-5f82-4cda-b2b0-890cd9fed871"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("5420c755-0157-434e-81e6-2627f7ab8803"));

            migrationBuilder.DeleteData(
                table: "tblPrizeSplits",
                keyColumn: "Id",
                keyValue: new Guid("c848378a-f77f-45bb-835e-d2fb51e447b5"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("00044c45-67b6-4041-9ac5-1385c67d027c"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("5ab8b956-229f-48fd-ba0a-b7e7ec4c8ca9"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("a7db21cc-ccef-47b3-b63c-14ef00532647"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("dffdf07e-0774-416a-b257-844ec537f44a"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptions",
                keyColumn: "Id",
                keyValue: new Guid("0f87272a-b661-4468-bbc7-5b190a9d06fc"));

            migrationBuilder.DeleteData(
                table: "tblTelemeteryEvents",
                keyColumn: "Id",
                keyValue: new Guid("bf4350d9-e2eb-42df-a758-a7efff08b7e3"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("34c7762e-12d3-418f-b52e-feee728fcb9a"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("a0e005e5-da23-4da7-916c-4ef5248a5725"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("ff85f210-2166-4ec8-85f2-dcc229dc254f"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("112de76e-46cf-405d-b8a6-6c7913b37e0b"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("7063d2df-1ed9-4c81-a0a3-8aea7a21ab8f"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("5ecac545-a469-434d-957f-ca0397907b35"));

            migrationBuilder.DeleteData(
                table: "tblWallets",
                keyColumn: "Id",
                keyValue: new Guid("e57c54d6-ee5b-4933-a96f-6f6602b475b7"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("045c1e94-7cbe-425d-b5d8-33b138e2b1ca"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("16186497-4e39-4b6a-92bc-11b754214905"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("36a4c96b-dbfb-454b-98c3-0c4b56785e7b"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("7295b887-15b6-403c-9455-2629fac2fb3d"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8a7f383f-5219-4aec-ab31-ad439699f4c0"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("a470b16b-2a8c-4a5c-b73e-72cca3aaa443"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("c5bcd54e-c580-4c96-a887-e4cb1da499b4"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("d4ab722c-48c2-415f-934f-c903c6e1d290"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("eb580a76-c0a9-4b6a-a30a-86a15342672b"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("124cc7bb-7d99-4026-870a-15765d1e8d0c"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ff08db8d-c056-40a0-ba55-d2c66b5f8f93"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("682d135d-531f-42bc-a763-dea5fc1a3473"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("87299a06-49ef-4aec-bb73-6aab2e10b804"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("5077d141-fa5a-4dfb-81d7-a81d7970fbd0"));

            migrationBuilder.DeleteData(
                table: "tblPuzzles",
                keyColumn: "Id",
                keyValue: new Guid("248662de-5b80-4fc2-9e6a-810891d680b1"));

            migrationBuilder.DeleteData(
                table: "tblSubscriptionStatuses",
                keyColumn: "Id",
                keyValue: new Guid("9edddd65-0a5a-43ff-9bbd-6225c879061d"));

            migrationBuilder.DeleteData(
                table: "tblTournaments",
                keyColumn: "Id",
                keyValue: new Guid("4e199274-c000-4aae-ad1a-2958e9c0b229"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("e690b5ad-ece6-4a54-9b32-eead979194c9"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("84f6420a-ab54-4c13-b307-c11094a19cfc"));

            migrationBuilder.DeleteData(
                table: "tblGrids",
                keyColumn: "Id",
                keyValue: new Guid("26cfa400-61f2-4deb-8c09-81e184bcddf4"));

            migrationBuilder.DeleteData(
                table: "tblPuzzleStorages",
                keyColumn: "Id",
                keyValue: new Guid("3b9cf661-9459-4627-84cb-36b41b38212a"));

            migrationBuilder.DeleteData(
                table: "tblTournamentStatuses",
                keyColumn: "Id",
                keyValue: new Guid("1ef66505-f422-4782-8c24-094b4362f80a"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("9e52a915-ca38-4861-8dc5-fa815a9fb9e0"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("0dc522ba-a38c-44ab-9666-61c050eb8d12"));

            migrationBuilder.DeleteData(
                table: "tblDifficulties",
                keyColumn: "Id",
                keyValue: new Guid("9ece5c03-1309-4a4d-9773-5abe41647b61"));

            migrationBuilder.DeleteData(
                table: "tblPlayers",
                keyColumn: "Id",
                keyValue: new Guid("f7cee1ff-d45e-487a-a114-cf58294c1cc2"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("3150260e-5b21-4bf9-b82b-e877e2e4238c"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("8151575d-5682-43d6-b2ab-ca5bf630ef12"));

            migrationBuilder.DeleteData(
                table: "tblAgeZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("eb77e58d-dd58-43bb-8a75-3845ab8f002e"));

            migrationBuilder.DeleteData(
                table: "tblAgeBrackets",
                keyColumn: "Id",
                keyValue: new Guid("ce167ee6-0392-429c-8923-c99aec51ad16"));

            migrationBuilder.DeleteData(
                table: "tblZipBrackets",
                keyColumn: "Id",
                keyValue: new Guid("833ddda3-a24f-4f08-a550-0dd06ea3c082"));

            migrationBuilder.RenameTable(
                name: "tblCell",
                newName: "tblCells");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "tblCells",
                newName: "value");

            migrationBuilder.RenameIndex(
                name: "IX_tblCell_GridId_Row_Column",
                table: "tblCells",
                newName: "IX_tblCells_GridId_Row_Column");

            migrationBuilder.AddColumn<Guid>(
                name: "PlayerIds",
                table: "tblTournaments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "PrizeSplitId",
                table: "tblTournaments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "tblTournamentId",
                table: "tblPrizeSplits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Values",
                table: "tblClues",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "ClueType",
                table: "tblClues",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<Guid>(
                name: "tblGridId",
                table: "tblClues",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "tblCells",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblCells",
                table: "tblCells",
                column: "Id");

            migrationBuilder.InsertData(
                table: "tblAgeBrackets",
                columns: new[] { "Id", "MaxAge", "MinAge", "Name" },
                values: new object[,]
                {
                    { new Guid("0dbc94d6-ba35-4489-98cb-a72378db4dd2"), 4, 0, "0-4" },
                    { new Guid("12de37f9-933d-41cc-9324-b86efb8c8dcf"), 76, 73, "73-76" },
                    { new Guid("187b2223-b1e7-46e8-9a47-168da75e3696"), 32, 29, "29-32" },
                    { new Guid("1df04420-19d0-4bc9-a497-388cdd28985c"), 12, 9, "9-12" },
                    { new Guid("20e56bb3-2861-4fbe-9fb4-8aac856a3f33"), 20, 17, "17-20" },
                    { new Guid("279ecc97-6a6c-4f1b-9658-caf796b5ff96"), 60, 57, "57-60" },
                    { new Guid("2c446e75-f062-412a-a10c-50d635dc3d59"), 40, 37, "37-40" },
                    { new Guid("3144e4a6-35e3-479e-8d48-ffd277cc674e"), 28, 25, "25-28" },
                    { new Guid("38c2fdcb-4bca-402d-806c-ae370d8fcc3a"), 92, 89, "89-92" },
                    { new Guid("3e8bb48b-e30b-4ad2-b3e9-f1e62095ac84"), 16, 13, "13-16" },
                    { new Guid("489691e4-1894-429e-ad64-6d0d929decc3"), 48, 45, "45-48" },
                    { new Guid("65041b70-20b5-4658-853a-b8940b23ed9e"), 80, 77, "77-80" },
                    { new Guid("694a7ced-6998-4930-8792-94e3baed27ff"), 36, 33, "33-36" },
                    { new Guid("73f4d5ef-2922-482a-8b0d-48e880f0fcf2"), 84, 81, "81-84" },
                    { new Guid("7c3f74f5-4411-4cc4-993f-c5e10016212e"), 68, 65, "65-68" },
                    { new Guid("853f77b9-5064-47f4-be4d-785de46df478"), 8, 5, "5-8" },
                    { new Guid("862d0d1a-72c6-45ae-92c9-59db71763b49"), 96, 93, "93-96" },
                    { new Guid("8ccb1b70-f423-4736-9fce-b4fa2ab3d8a2"), 88, 85, "85-88" },
                    { new Guid("90690e2c-c2a7-4d66-89b4-aafe86ac93f5"), 52, 49, "49-52" },
                    { new Guid("91bd2592-7b35-4549-bb6c-f2363f2a72cd"), 64, 61, "61-64" },
                    { new Guid("a64c1841-4445-4441-8ad1-5f4a3d09b857"), 72, 69, "69-72" },
                    { new Guid("c405a449-1451-47f7-9cc4-fef505c09516"), 100, 97, "97-100" },
                    { new Guid("c636a70d-67c1-4326-a657-d3406aba0b4a"), 24, 21, "21-24" },
                    { new Guid("c974d39b-93a8-4b77-8107-f5dc8b5b6bfa"), 56, 53, "53-56" },
                    { new Guid("e9029089-d900-466b-8c51-d5d7424e8072"), 44, 41, "41-44" }
                });

            migrationBuilder.InsertData(
                table: "tblDifficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("40bc6fac-f6f5-4cac-bb30-56d993dce755"), "Practice" },
                    { new Guid("42df77b4-bed6-4f42-a3d1-e76a94e65a0d"), "Medium" },
                    { new Guid("50620a0e-03fc-4d48-9e65-4e55843745c1"), "Easy" },
                    { new Guid("80e35d46-bf7f-494b-9bb2-c5228bc3e928"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "tblSubscriptionStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("143d9ea8-76ae-483c-b41c-2816aaf68dd1"), "Active" },
                    { new Guid("21aa6b44-0221-4920-97df-8ff60b7bddb3"), "Inactive" },
                    { new Guid("3823947c-6d2a-4327-a9cf-33d43ea322e6"), "Cancelled" },
                    { new Guid("5b0569c4-8a21-40e1-b563-c6d90017c48c"), "Suspended" },
                    { new Guid("611f7b86-f2b8-44d8-90c8-be98009ebd48"), "HoldingForTournament" }
                });

            migrationBuilder.InsertData(
                table: "tblTournamentStatuses",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("003ccf20-fa34-4506-8b77-083b912743c4"), "Open" },
                    { new Guid("6f4a2796-c85d-40c9-a034-f65c2d7505a8"), "Active" },
                    { new Guid("a8133aba-3c1f-47de-8cd0-f9db5673d8ed"), "Completed" },
                    { new Guid("c0f2c724-dc94-432b-8ee3-648e163c5da7"), "Cancelled" }
                });

            migrationBuilder.InsertData(
                table: "tblZipBrackets",
                columns: new[] { "Id", "Description", "MaxZip", "MinZip" },
                values: new object[,]
                {
                    { new Guid("1ddb181a-7794-46ce-a29a-f40a8477a67a"), "10200-10299", 10299, 10200 },
                    { new Guid("5fd0d6ef-6168-477f-ac47-91ec30f889bf"), "11100-11199", 11199, 11100 },
                    { new Guid("66a65ae0-100b-4cad-b649-7967e42afd2b"), "10500-10599", 10599, 10500 },
                    { new Guid("6ad674eb-e871-4a17-8d02-a3a44868cc58"), "10800-10899", 10899, 10800 },
                    { new Guid("6ed7ebda-16af-4aa3-9b9b-8a7affe3fb4d"), "10300-10399", 10399, 10300 },
                    { new Guid("8a581af9-38ec-48f2-af41-6020714418bf"), "10000-10099", 10099, 10000 },
                    { new Guid("8eefc0ce-0f0b-45ef-a1e6-bd20e2093995"), "10600-10699", 10699, 10600 },
                    { new Guid("9b72a700-f1bb-4a55-b39c-dbe474573408"), "11000-11099", 11099, 11000 },
                    { new Guid("a1617296-3f61-452b-8cee-4f32c11d36b8"), "10700-10799", 10799, 10700 },
                    { new Guid("c198129f-0b1c-4935-a945-9bb5e3704c0e"), "10100-10199", 10199, 10100 },
                    { new Guid("e06e1047-f6f1-4a45-8c99-f4b14915fd98"), "10900-10999", 10999, 10900 },
                    { new Guid("e85f2a56-ddd9-4e56-933a-b3ef9e2b2722"), "10400-10499", 10499, 10400 }
                });

            migrationBuilder.InsertData(
                table: "tblAgeZipBrackets",
                columns: new[] { "Id", "AgeBracketId", "ZipBracketId" },
                values: new object[,]
                {
                    { new Guid("04fe3c5d-08f6-4cad-bbfc-baf3dd085eb1"), new Guid("3e8bb48b-e30b-4ad2-b3e9-f1e62095ac84"), new Guid("c198129f-0b1c-4935-a945-9bb5e3704c0e") },
                    { new Guid("b94102bd-3f56-4d4f-9bdc-4ec37b658564"), new Guid("853f77b9-5064-47f4-be4d-785de46df478"), new Guid("8a581af9-38ec-48f2-af41-6020714418bf") },
                    { new Guid("e25967e4-4c2f-44e1-b193-4db4b7cc17e6"), new Guid("1df04420-19d0-4bc9-a497-388cdd28985c"), new Guid("1ddb181a-7794-46ce-a29a-f40a8477a67a") }
                });

            migrationBuilder.InsertData(
                table: "tblGrids",
                columns: new[] { "Id", "DifficultyId" },
                values: new object[,]
                {
                    { new Guid("4a15b721-cff5-4a9e-8e98-43e5a1b8e4c6"), new Guid("50620a0e-03fc-4d48-9e65-4e55843745c1") },
                    { new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), new Guid("40bc6fac-f6f5-4cac-bb30-56d993dce755") },
                    { new Guid("ef3c9fae-50c5-485a-96db-9d5ec38424db"), new Guid("42df77b4-bed6-4f42-a3d1-e76a94e65a0d") }
                });

            migrationBuilder.InsertData(
                table: "tblCells",
                columns: new[] { "Id", "Column", "GridId", "Row", "value" },
                values: new object[,]
                {
                    { new Guid("013c6f12-1b33-4ded-9594-411848319ced"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("014851da-e658-46f4-81cd-14ef245d12ec"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("024612fd-e832-4ea8-938c-35cdfd1200e5"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("03dc8a50-ebe8-40de-8c0e-04bc619b8e7b"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("05b126fb-a779-4868-b424-b5841abad79b"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("065b4066-55d9-4bba-89ee-c832c83103e5"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 0 },
                    { new Guid("0705e747-95f2-47e3-8c43-30664d757c2c"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("0a19e1af-7345-4feb-bf1f-79c479f13be8"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("0b084613-da25-4292-a290-48bdbc028116"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 0 },
                    { new Guid("0c3b3316-cf25-43bb-b8a9-c2fa8c4a5dbc"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("0d3fe2a0-bfb8-47d2-8ebe-9441b11eba33"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("123335ed-e2dd-4998-9359-11475675f63d"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("15ede2b6-3550-4a9b-a186-50d7ab5c1cb2"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("18c33c88-194a-4afa-9800-54a007997815"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("1dc80211-61ee-4f31-9173-f7f2e172c71d"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("226ce15a-bc7a-4fb2-b6ca-d8d72bb4b06a"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("241b82da-39bd-4307-bf2a-c5a628850a03"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("25e30c6d-d9c7-43cb-9b14-21ab12483dfa"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("27fd5b5d-f531-42a9-ae0f-decc1a28e86f"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("2aa25586-7f10-4620-b8b9-60d3fa6c050e"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("3783bc21-d046-4eed-8fb4-8d802bd9e556"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("3811d37e-2bef-412e-888d-95295934766c"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("41ed769d-5ce5-4e12-a792-5c6c58cd9ae1"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("42f4686e-6dd9-4239-9ccd-fa533c3d17ab"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("45986ab1-92b9-44fc-bc48-102a05dd1f95"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("460213c1-4737-436e-be81-8814ee4d2978"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("49919e70-6bc0-4441-bd2d-276d6ceb9495"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("4fde6245-8b32-440a-9f72-5a8d8a03ec17"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("5ae1911f-4b0b-4856-815a-e88dfcf906fc"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("5b752eec-2741-4f76-aed6-eb4924a2d773"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("5c1c8987-a484-497e-84cf-1a64fd62acfe"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("5e72edb7-5000-47d3-affc-8747c43fb147"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("60cbef23-1202-4de5-bcf3-fc0eafd06025"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("6609443a-fa48-4e57-b330-319d3ffe943d"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("67039aa6-e0ab-4ff4-8ee7-37ee0eaf352e"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("6acc66c3-5570-49d4-a1af-c8ebe0c24483"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("7071bda4-6d9b-4f36-abf1-d0fd8b98f33f"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 0 },
                    { new Guid("709fdf4d-616e-4057-858e-e71ecdd24140"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("73c068ae-5518-4843-b7c1-744498b2ca6f"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("7555ee06-c7c1-4c36-a820-1b0906f1a972"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 0 },
                    { new Guid("771013aa-726c-47c4-b25f-8631a270e73d"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("7739883c-1000-422a-be38-6db9d1f784ac"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("7d89b61a-6710-4d1d-9408-51ebdb449ab1"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("84553f9e-9d6f-4c57-9a62-fc6bbf62a7e0"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("8606772d-f58c-4fc1-9209-7150e8aac05a"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("863f71f0-60d3-486e-ab64-2b0b8756cb88"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 0 },
                    { new Guid("87f4675e-245f-466d-b1ca-d019b5ee8155"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("8b81b307-c0ed-4820-8f03-fe71f3d8f0a1"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("8b9db429-9bd2-4242-a416-34f5f8759a39"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("8d0b999f-c176-4ab9-81e7-08becd8f864c"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("8e15f9d1-c768-4169-bb56-20e0dfce51a9"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("8e489848-13f6-42d7-a39f-361768688d32"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("908720fa-9777-4915-88bc-5b18de212d8e"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("91de1689-d9f4-4886-adfc-9c00058318f6"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("91f8f5a6-147b-450c-95b0-bf8192699435"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("92834efd-1df2-4206-a4b9-c4c1ecb8d281"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("9465e90b-50ae-4aea-8697-30160fc6c0e9"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("988b4d00-4381-41fc-9f2e-54b5b9bda08a"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("996b9852-ab56-4c3b-af3b-42bdddd053b3"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("9b7241ef-8d01-49d5-aca9-24755ccf4054"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("9df54abf-da54-485f-8a32-03cd5c2ef0fd"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("9fb621ca-8678-4faf-a0f0-4421e6795c86"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("a41fbe7c-dd9c-4020-9fcd-5005719ac15f"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("a4a8510a-cfad-4a4b-bc43-4f7a6ddb0f0e"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("a5a1ff12-3249-4cd9-a02d-4ecd081fdbe0"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("aa63b468-e1f5-4a19-97c5-a924f3caf96c"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("ac74906b-5671-479a-818e-6ff138c4a560"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("ad2e0a0e-81ad-471e-8729-dd83ec4f7a73"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("ae348de1-f5c7-4244-b624-d0ab76134672"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 1 },
                    { new Guid("ae687247-77b3-48c6-8608-d1a78e5ce059"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 0 },
                    { new Guid("b0ffbe23-3868-4767-acdb-c1a77495907a"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 0 },
                    { new Guid("b34b7c10-1a17-4754-bb0f-7967f554120c"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("b8d832fd-53cf-47a1-a718-4a56f69e52e1"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("bad0f84e-d640-4678-ad9a-418e4570de62"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, 1 },
                    { new Guid("bb80983f-dc0a-4e69-8611-8db3cc722be3"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("bd12ba9c-e7a1-464b-9ea1-0e0cf5ce2d8b"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("be0de0d0-08d5-45bf-9947-e1a944871971"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("be42beab-c5e8-46fe-b337-eaa011107e2b"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 0 },
                    { new Guid("bef2efcb-7c92-4dd5-a162-cb588cdc87f4"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("c0924e5e-5944-49e7-ac31-e470cd173573"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("c2189046-4b64-46d2-b6db-6d673dea8b6e"), 6, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("c5123172-e868-4bed-ae13-28049b492451"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, 1 },
                    { new Guid("cd3638e8-62d9-4150-827b-5e6b9d13c7f0"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("d037ace1-3029-4f27-a2e2-ef1dfe2032d4"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("d174fd80-aa7a-44aa-85a5-aab217654121"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("d67f8dc5-d40a-4c3a-888b-e8af1f243581"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, 0 },
                    { new Guid("da90b047-199a-4395-bcc0-fe3b59bbeed6"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("deed6816-a2b2-4b00-96d4-f307f72e3fd2"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("df48820c-da4a-4918-b520-c6620b396653"), 2, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("e54f594a-b6b3-4421-8536-cc550c77bbb7"), 9, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, 1 },
                    { new Guid("e7613313-9ca5-4314-adbb-2ab6f89edb5b"), 8, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, 1 },
                    { new Guid("e8c080e2-9ad3-4cc0-a48e-a49b2b35dacd"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 0 },
                    { new Guid("e98f072e-b30c-48bf-a8b0-a6cb8e340db5"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 },
                    { new Guid("efdc8765-793f-4ca1-91d5-637f399b7575"), 0, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, 1 },
                    { new Guid("f2460718-66fb-408d-ae9c-582c658edcf0"), 5, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("f95d35c3-6b3b-46c3-bc2b-74deb9a30f0a"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, 1 },
                    { new Guid("f9632ef8-ba02-4fba-998b-f86af7be5adf"), 3, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("fa8f7560-8a6d-4d04-9517-02b3ab584508"), 1, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, 1 },
                    { new Guid("fc6ec2ae-d90a-4a6b-b4b6-a39f989db6c0"), 4, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, 1 },
                    { new Guid("fd73f55e-b18e-4988-a5aa-934bd3328618"), 7, new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, 1 }
                });

            migrationBuilder.InsertData(
                table: "tblClues",
                columns: new[] { "Id", "ClueType", "GridId", "Index", "Values", "tblGridId" },
                values: new object[,]
                {
                    { new Guid("00bc4336-c4c3-4366-a5db-296754e46045"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, "1", null },
                    { new Guid("074bd093-378c-4665-a2b9-b364f78d8884"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, "1", null },
                    { new Guid("0d5f259a-998d-4d41-ba9f-09c142c5e545"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, "1", null },
                    { new Guid("198c42a0-9b71-41f7-991b-9c1958aa5fc9"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 4, "1", null },
                    { new Guid("40bac0ab-99c6-4a81-b076-59a442e4f0b9"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, "1", null },
                    { new Guid("6e96c9f7-6ad7-4c79-a534-e577ec2cfbe8"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, "1", null },
                    { new Guid("8e10c5c5-d783-4e52-900e-80ae19122ba5"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, "1", null },
                    { new Guid("a5653c76-3b3b-4d2e-9657-eba5ae069857"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 6, "1", null },
                    { new Guid("a5e2ad96-b079-4df4-8b42-8bfc0db07bdf"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, "1", null },
                    { new Guid("a6250255-67f6-44d9-96fd-dece5efc9bed"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, "1", null },
                    { new Guid("a8561266-c6e5-4546-b1e8-1cef8ee40c8d"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 0, "1", null },
                    { new Guid("b5781379-ed42-4e85-9d70-789019fbb724"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 8, "1", null },
                    { new Guid("b8dba180-7aa4-40f1-8d6a-4c42a769da14"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 1, "1", null },
                    { new Guid("cb634d68-3a32-4f47-9740-ab1b21334b3d"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 7, "1", null },
                    { new Guid("d88ce9ec-2d78-4b90-b9d0-1a69fa9b97b2"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, "1", null },
                    { new Guid("d9dec7be-929f-4e6f-a509-2f2e463c0fb6"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 3, "1", null },
                    { new Guid("e3e0832e-0859-4b22-83f3-70469ecb01dd"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 5, "1", null },
                    { new Guid("ecfa3703-085c-492d-852b-63c4f3a6390f"), "Column", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, "1", null },
                    { new Guid("f46d952b-ab57-4cd9-beb9-a7826e856fb9"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 2, "1", null },
                    { new Guid("f9b733c6-33fa-4cea-9d0e-36e24f377776"), "Row", new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), 9, "1", null }
                });

            migrationBuilder.InsertData(
                table: "tblPlayers",
                columns: new[] { "Id", "Age", "AgeBracketId", "AgeZipBracketId", "BirthDate", "CurrentTournamentScore", "Email", "LeaderboardId", "ThemeId", "TournamentId", "Username", "Zip", "ZipBracketId", "password" },
                values: new object[,]
                {
                    { new Guid("0837edbd-1a88-4d0f-8419-b5ebb69da592"), 40, new Guid("c636a70d-67c1-4326-a657-d3406aba0b4a"), new Guid("04fe3c5d-08f6-4cad-bbfc-baf3dd085eb1"), new DateOnly(1985, 10, 1), 120, "charlie@test.com", null, 2, null, "Charlie", 10001, new Guid("c198129f-0b1c-4935-a945-9bb5e3704c0e"), "hashed" },
                    { new Guid("29962416-9cad-499c-a2b0-e4af25a0c424"), 15, new Guid("3e8bb48b-e30b-4ad2-b3e9-f1e62095ac84"), new Guid("b94102bd-3f56-4d4f-9bdc-4ec37b658564"), new DateOnly(2010, 5, 1), 90, "bravo@test.com", null, 1, null, "Bravo", 15000, new Guid("8a581af9-38ec-48f2-af41-6020714418bf"), "hashed" },
                    { new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450"), 26, new Guid("3144e4a6-35e3-479e-8d48-ffd277cc674e"), new Guid("e25967e4-4c2f-44e1-b193-4db4b7cc17e6"), new DateOnly(2000, 1, 1), 150, "alpha@test.com", null, 4, null, "Alpha", 90210, new Guid("1ddb181a-7794-46ce-a29a-f40a8477a67a"), "hashed" }
                });

            migrationBuilder.InsertData(
                table: "tblTournaments",
                columns: new[] { "Id", "AgeZipBracketId", "CreatedOn", "EndDate", "MaxPlayers", "PlayerIds", "PoolValue", "PrizeSplitId", "StartDate", "TAZBNumber", "TournamentStatusId" },
                values: new object[,]
                {
                    { new Guid("147d5fff-9727-431a-a250-9a15c5de9b4f"), new Guid("b94102bd-3f56-4d4f-9bdc-4ec37b658564"), new DateTime(2026, 3, 1, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8873), new DateTime(2026, 3, 15, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8885), 10, new Guid("00000000-0000-0000-0000-000000000000"), 70m, new Guid("00000000-0000-0000-0000-000000000000"), new DateTime(2026, 3, 1, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8883), 0, new Guid("6f4a2796-c85d-40c9-a034-f65c2d7505a8") },
                    { new Guid("77be555c-15f9-44cc-bcf0-51a2998ae189"), new Guid("e25967e4-4c2f-44e1-b193-4db4b7cc17e6"), new DateTime(2026, 3, 1, 21, 31, 41, 330, DateTimeKind.Local).AddTicks(6631), new DateTime(2026, 3, 15, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(7569), 10000000, new Guid("00000000-0000-0000-0000-000000000000"), 0m, new Guid("00000000-0000-0000-0000-000000000000"), new DateTime(2026, 3, 1, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(7070), 0, new Guid("6f4a2796-c85d-40c9-a034-f65c2d7505a8") },
                    { new Guid("8288671b-d239-4bfb-9743-9cd3004b0e27"), new Guid("b94102bd-3f56-4d4f-9bdc-4ec37b658564"), new DateTime(2026, 3, 1, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8890), new DateTime(2026, 3, 15, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8893), 10, new Guid("00000000-0000-0000-0000-000000000000"), 70m, new Guid("00000000-0000-0000-0000-000000000000"), new DateTime(2026, 3, 1, 21, 31, 41, 333, DateTimeKind.Local).AddTicks(8892), 0, new Guid("6f4a2796-c85d-40c9-a034-f65c2d7505a8") }
                });

            migrationBuilder.InsertData(
                table: "tblPrizeSplits",
                columns: new[] { "Id", "Percent", "Place", "TournamentId", "tblTournamentId" },
                values: new object[,]
                {
                    { new Guid("a1e1c033-78a2-481c-9f41-e3e8fe65cf4e"), 5m, 3, new Guid("77be555c-15f9-44cc-bcf0-51a2998ae189"), null },
                    { new Guid("adc6ff6b-4e28-4864-98c6-70275e2552a7"), 10m, 2, new Guid("77be555c-15f9-44cc-bcf0-51a2998ae189"), null },
                    { new Guid("b1c6beac-2d76-44ef-8e04-c1842d1f3ab2"), 45m, 1, new Guid("77be555c-15f9-44cc-bcf0-51a2998ae189"), null }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzleStorages",
                columns: new[] { "Id", "PlayerId" },
                values: new object[] { new Guid("b4141654-53af-47a7-be40-281d261fc9ae"), new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450") });

            migrationBuilder.InsertData(
                table: "tblSubscriptions",
                columns: new[] { "Id", "AutoRenew", "CreatedOn", "EndDate", "HoldUntil", "PlayerId", "StartDate", "SubscriptionStatusId" },
                values: new object[] { new Guid("7a323cd9-a50d-4e29-a2f6-7414b42e47d2"), true, new DateTime(2026, 3, 2, 2, 31, 41, 351, DateTimeKind.Utc).AddTicks(2811), null, null, new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450"), new DateTime(2026, 2, 1, 21, 31, 41, 351, DateTimeKind.Local).AddTicks(3756), new Guid("143d9ea8-76ae-483c-b41c-2816aaf68dd1") });

            migrationBuilder.InsertData(
                table: "tblWallets",
                columns: new[] { "Id", "Balance", "LastUpdated", "LifetimeEarnings", "PendingEarnings", "PlayerId" },
                values: new object[,]
                {
                    { new Guid("7215a6b2-36b0-4b62-bfac-3df1720fe33d"), 50.0, new DateTime(2026, 3, 1, 21, 31, 41, 348, DateTimeKind.Local).AddTicks(2359), 200.0, 10.0, new Guid("29962416-9cad-499c-a2b0-e4af25a0c424") },
                    { new Guid("f2034260-c8f8-4343-8993-663e1972042d"), 100.0, new DateTime(2026, 3, 1, 21, 31, 41, 348, DateTimeKind.Local).AddTicks(1793), 500.0, 20.0, new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450") }
                });

            migrationBuilder.InsertData(
                table: "tblPuzzles",
                columns: new[] { "Id", "GridId", "IsChecked", "PuzzleErrors", "PuzzleScore", "PuzzleStorageId" },
                values: new object[] { new Guid("c120844a-ad68-49ec-a1b7-771b0fc22ac8"), new Guid("74089a1f-933f-41a7-b181-b0f9b358dd2c"), false, 0, 10, new Guid("b4141654-53af-47a7-be40-281d261fc9ae") });

            migrationBuilder.InsertData(
                table: "tblTelemeteryEvents",
                columns: new[] { "Id", "DidCheat", "EndTime", "PlayerId", "PuzzleId", "StartTime" },
                values: new object[] { new Guid("221625f7-b887-4e15-a025-8707f07450a8"), false, new DateTime(2026, 3, 1, 21, 31, 41, 375, DateTimeKind.Local).AddTicks(41), new Guid("3f47d946-2abf-467c-a6c5-cd75d6852450"), new Guid("c120844a-ad68-49ec-a1b7-771b0fc22ac8"), new DateTime(2026, 3, 1, 21, 26, 41, 374, DateTimeKind.Local).AddTicks(9544) });

            migrationBuilder.CreateIndex(
                name: "IX_tblPrizeSplits_tblTournamentId",
                table: "tblPrizeSplits",
                column: "tblTournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblClues_tblGridId",
                table: "tblClues",
                column: "tblGridId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCells_tblGrids_GridId",
                table: "tblCells",
                column: "GridId",
                principalTable: "tblGrids",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblClues_tblGrids_tblGridId",
                table: "tblClues",
                column: "tblGridId",
                principalTable: "tblGrids",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_tblPrizeSplits_tblTournaments_tblTournamentId",
                table: "tblPrizeSplits",
                column: "tblTournamentId",
                principalTable: "tblTournaments",
                principalColumn: "Id");
        }
    }
}
