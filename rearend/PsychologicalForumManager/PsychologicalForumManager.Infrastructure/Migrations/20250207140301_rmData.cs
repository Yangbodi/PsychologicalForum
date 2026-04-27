using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PsychologicalForumManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class rmData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("07c6bb66-5592-4efc-a21c-2bbfbcb46696"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("6453db3b-30d5-4038-9bb4-1a2c47fea627"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("7bba779a-564b-48fa-8605-3c80ad7a1744"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("7f0f636f-4472-4de8-9062-001cdf9d5d30"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("8478501d-643a-47a5-a71b-85ac809bc7eb"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("91d006b3-832c-4784-a7cd-5481924c4ea3"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("f57b260f-cb97-4a56-a02d-ce66db420a69"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("8178e2d7-06dd-41a7-9d2f-5f2bd484a6a2"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("aa4daeb9-8ba9-4e67-bf31-bfa99814580a"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("ceb9e776-d4b3-4e02-b550-ff6ad601dc51"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ForumSections",
                columns: new[] { "Id", "CreateTime", "Description", "IconUrl", "IsDeleted", "Name", "ParentId", "SortOrder", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("8178e2d7-06dd-41a7-9d2f-5f2bd484a6a2"), new DateTime(2025, 2, 7, 13, 51, 8, 983, DateTimeKind.Utc).AddTicks(1635), "探讨个人成长、自我认知和心理健康话题", "/public/icon/V2.0心理咨询.png", false, "心理成长", null, 1, null },
                    { new Guid("aa4daeb9-8ba9-4e67-bf31-bfa99814580a"), new DateTime(2025, 2, 7, 13, 51, 8, 983, DateTimeKind.Utc).AddTicks(1649), "学习困扰、考试焦虑、升学压力等话题交流", "/public/icon/V2.0心理咨询.png", false, "学业压力", null, 3, null },
                    { new Guid("ceb9e776-d4b3-4e02-b550-ff6ad601dc51"), new DateTime(2025, 2, 7, 13, 51, 8, 983, DateTimeKind.Utc).AddTicks(1637), "分享情感经历，探讨情感困扰与解决之道", "/public/icon/V2.0心理咨询.png", false, "情感世界", null, 2, null },
                    { new Guid("07c6bb66-5592-4efc-a21c-2bbfbcb46696"), new DateTime(2025, 2, 7, 13, 51, 8, 983, DateTimeKind.Utc).AddTicks(1671), "认识自我，探索内心世界", "/public/icon/自我认知.png", false, "自我认知", new Guid("8178e2d7-06dd-41a7-9d2f-5f2bd484a6a2"), 1, null },
                    { new Guid("6453db3b-30d5-4038-9bb4-1a2c47fea627"), new DateTime(2025, 2, 7, 13, 51, 8, 983, DateTimeKind.Utc).AddTicks(1690), "恋爱中的困惑与建议", "/public/icon/V2.0心理咨询.png", false, "恋爱关系", new Guid("ceb9e776-d4b3-4e02-b550-ff6ad601dc51"), 1, null },
                    { new Guid("7bba779a-564b-48fa-8605-3c80ad7a1744"), new DateTime(2025, 2, 7, 13, 51, 8, 983, DateTimeKind.Utc).AddTicks(1692), "社交困扰与人际关系探讨", "/public/icon/V2.0心理咨询.png", false, "人际交往", new Guid("ceb9e776-d4b3-4e02-b550-ff6ad601dc51"), 2, null },
                    { new Guid("7f0f636f-4472-4de8-9062-001cdf9d5d30"), new DateTime(2025, 2, 7, 13, 51, 8, 983, DateTimeKind.Utc).AddTicks(1705), "学习方法与学习动力", "/public/icon/V2.0心理咨询.png", false, "学习困扰", new Guid("aa4daeb9-8ba9-4e67-bf31-bfa99814580a"), 2, null },
                    { new Guid("8478501d-643a-47a5-a71b-85ac809bc7eb"), new DateTime(2025, 2, 7, 13, 51, 8, 983, DateTimeKind.Utc).AddTicks(1703), "考试压力与应对方法", "/public/icon/V2.0心理咨询.png", false, "考试焦虑", new Guid("aa4daeb9-8ba9-4e67-bf31-bfa99814580a"), 1, null },
                    { new Guid("91d006b3-832c-4784-a7cd-5481924c4ea3"), new DateTime(2025, 2, 7, 13, 51, 8, 983, DateTimeKind.Utc).AddTicks(1676), "专业心理咨询交流与分享", "/public/icon/V2.0心理咨询.png", false, "心理咨询", new Guid("8178e2d7-06dd-41a7-9d2f-5f2bd484a6a2"), 3, null },
                    { new Guid("f57b260f-cb97-4a56-a02d-ce66db420a69"), new DateTime(2025, 2, 7, 13, 51, 8, 983, DateTimeKind.Utc).AddTicks(1673), "学习调节情绪的方法和技巧", "/public/icon/V2.0心理咨询.png", false, "情绪管理", new Guid("8178e2d7-06dd-41a7-9d2f-5f2bd484a6a2"), 2, null }
                });
        }
    }
}
