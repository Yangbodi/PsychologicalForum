using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PsychologicalForumManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ForumSections",
                columns: new[] { "Id", "CreateTime", "Description", "IconUrl", "IsDeleted", "Name", "ParentId", "SortOrder", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("04a19b9f-6c96-434d-a889-58529de09573"), new DateTime(2025, 2, 7, 10, 22, 28, 354, DateTimeKind.Utc).AddTicks(1057), "分享情感经历，探讨情感困扰与解决之道", "/public/icon/V2.0心理咨询.png", false, "情感世界", null, 2, null },
                    { new Guid("4e0512b8-8851-455b-87f1-f415546e97ea"), new DateTime(2025, 2, 7, 10, 22, 28, 354, DateTimeKind.Utc).AddTicks(1054), "探讨个人成长、自我认知和心理健康话题", "/public/icon/V2.0心理咨询.png", false, "心理成长", null, 1, null },
                    { new Guid("d8bf6c0f-514f-4174-abbd-e14a212db705"), new DateTime(2025, 2, 7, 10, 22, 28, 354, DateTimeKind.Utc).AddTicks(1059), "学习困扰、考试焦虑、升学压力等话题交流", "/public/icon/V2.0心理咨询.png", false, "学业压力", null, 3, null },
                    { new Guid("034271da-5a0d-435c-91a5-9f9bca1f86de"), new DateTime(2025, 2, 7, 10, 22, 28, 354, DateTimeKind.Utc).AddTicks(1111), "学习方法与学习动力", "/public/icon/V2.0心理咨询.png", false, "学习困扰", new Guid("d8bf6c0f-514f-4174-abbd-e14a212db705"), 2, null },
                    { new Guid("20428129-0e40-4544-8866-34d9f3032cbe"), new DateTime(2025, 2, 7, 10, 22, 28, 354, DateTimeKind.Utc).AddTicks(1082), "学习调节情绪的方法和技巧", "/public/icon/V2.0心理咨询.png", false, "情绪管理", new Guid("4e0512b8-8851-455b-87f1-f415546e97ea"), 2, null },
                    { new Guid("29111504-625f-40b0-8b69-78b2937e7711"), new DateTime(2025, 2, 7, 10, 22, 28, 354, DateTimeKind.Utc).AddTicks(1080), "认识自我，探索内心世界", "/public/icon/自我认知.png", false, "自我认知", new Guid("4e0512b8-8851-455b-87f1-f415546e97ea"), 1, null },
                    { new Guid("680d0ecf-ce09-45c6-9de7-4935d113aece"), new DateTime(2025, 2, 7, 10, 22, 28, 354, DateTimeKind.Utc).AddTicks(1099), "社交困扰与人际关系探讨", "/public/icon/V2.0心理咨询.png", false, "人际交往", new Guid("04a19b9f-6c96-434d-a889-58529de09573"), 2, null },
                    { new Guid("8171fd86-261c-4e9a-a381-0d0aa3b2c3c4"), new DateTime(2025, 2, 7, 10, 22, 28, 354, DateTimeKind.Utc).AddTicks(1085), "专业心理咨询交流与分享", "/public/icon/V2.0心理咨询.png", false, "心理咨询", new Guid("4e0512b8-8851-455b-87f1-f415546e97ea"), 3, null },
                    { new Guid("8cbfd613-dc74-495f-a102-1996d6d50109"), new DateTime(2025, 2, 7, 10, 22, 28, 354, DateTimeKind.Utc).AddTicks(1108), "考试压力与应对方法", "/public/icon/V2.0心理咨询.png", false, "考试焦虑", new Guid("d8bf6c0f-514f-4174-abbd-e14a212db705"), 1, null },
                    { new Guid("ce2cb9e2-fe29-422a-8daf-f1e00dc2a35f"), new DateTime(2025, 2, 7, 10, 22, 28, 354, DateTimeKind.Utc).AddTicks(1097), "恋爱中的困惑与建议", "/public/icon/V2.0心理咨询.png", false, "恋爱关系", new Guid("04a19b9f-6c96-434d-a889-58529de09573"), 1, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("034271da-5a0d-435c-91a5-9f9bca1f86de"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("20428129-0e40-4544-8866-34d9f3032cbe"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("29111504-625f-40b0-8b69-78b2937e7711"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("680d0ecf-ce09-45c6-9de7-4935d113aece"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("8171fd86-261c-4e9a-a381-0d0aa3b2c3c4"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("8cbfd613-dc74-495f-a102-1996d6d50109"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("ce2cb9e2-fe29-422a-8daf-f1e00dc2a35f"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("04a19b9f-6c96-434d-a889-58529de09573"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("4e0512b8-8851-455b-87f1-f415546e97ea"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("d8bf6c0f-514f-4174-abbd-e14a212db705"));
        }
    }
}
