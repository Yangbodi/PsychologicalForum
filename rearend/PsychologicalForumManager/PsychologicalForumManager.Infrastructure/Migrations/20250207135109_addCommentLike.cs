using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PsychologicalForumManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addCommentLike : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("1858b3f7-7c36-404c-a4b1-5cbdc305bf58"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("2bfe58b7-5c85-47db-8b3c-78678b9456cf"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("314da0b6-df4f-4982-ab27-de87cac277ca"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("3658eec7-41de-4c06-bbc4-2dd3f16881b3"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("74783042-e786-4cac-805c-c06f901ac0a1"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("ab6ba5a9-9f30-4e30-bee2-7224e233dd26"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("f1cfadf1-a203-4628-89fe-1462a478272d"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("352fb3d1-0946-4893-8742-19f0055980b2"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("f949f4cd-9302-4fe7-a25d-697279c0a2d1"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("fe69a2f2-5112-4f72-8cec-3e514b38ba55"));

            migrationBuilder.CreateTable(
                name: "CommentLikes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommentLikes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommentLikes_Comments_CommentId",
                        column: x => x.CommentId,
                        principalTable: "Comments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CommentLikes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_CommentLikes_CommentId_UserId",
                table: "CommentLikes",
                columns: new[] { "CommentId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CommentLikes_UserId",
                table: "CommentLikes",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CommentLikes");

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

            migrationBuilder.InsertData(
                table: "ForumSections",
                columns: new[] { "Id", "CreateTime", "Description", "IconUrl", "IsDeleted", "Name", "ParentId", "SortOrder", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("352fb3d1-0946-4893-8742-19f0055980b2"), new DateTime(2025, 2, 7, 11, 50, 49, 271, DateTimeKind.Utc).AddTicks(9316), "分享情感经历，探讨情感困扰与解决之道", "/public/icon/V2.0心理咨询.png", false, "情感世界", null, 2, null },
                    { new Guid("f949f4cd-9302-4fe7-a25d-697279c0a2d1"), new DateTime(2025, 2, 7, 11, 50, 49, 271, DateTimeKind.Utc).AddTicks(9313), "探讨个人成长、自我认知和心理健康话题", "/public/icon/V2.0心理咨询.png", false, "心理成长", null, 1, null },
                    { new Guid("fe69a2f2-5112-4f72-8cec-3e514b38ba55"), new DateTime(2025, 2, 7, 11, 50, 49, 271, DateTimeKind.Utc).AddTicks(9318), "学习困扰、考试焦虑、升学压力等话题交流", "/public/icon/V2.0心理咨询.png", false, "学业压力", null, 3, null },
                    { new Guid("1858b3f7-7c36-404c-a4b1-5cbdc305bf58"), new DateTime(2025, 2, 7, 11, 50, 49, 271, DateTimeKind.Utc).AddTicks(9356), "学习调节情绪的方法和技巧", "/public/icon/V2.0心理咨询.png", false, "情绪管理", new Guid("f949f4cd-9302-4fe7-a25d-697279c0a2d1"), 2, null },
                    { new Guid("2bfe58b7-5c85-47db-8b3c-78678b9456cf"), new DateTime(2025, 2, 7, 11, 50, 49, 271, DateTimeKind.Utc).AddTicks(9351), "认识自我，探索内心世界", "/public/icon/自我认知.png", false, "自我认知", new Guid("f949f4cd-9302-4fe7-a25d-697279c0a2d1"), 1, null },
                    { new Guid("314da0b6-df4f-4982-ab27-de87cac277ca"), new DateTime(2025, 2, 7, 11, 50, 49, 271, DateTimeKind.Utc).AddTicks(9379), "社交困扰与人际关系探讨", "/public/icon/V2.0心理咨询.png", false, "人际交往", new Guid("352fb3d1-0946-4893-8742-19f0055980b2"), 2, null },
                    { new Guid("3658eec7-41de-4c06-bbc4-2dd3f16881b3"), new DateTime(2025, 2, 7, 11, 50, 49, 271, DateTimeKind.Utc).AddTicks(9359), "专业心理咨询交流与分享", "/public/icon/V2.0心理咨询.png", false, "心理咨询", new Guid("f949f4cd-9302-4fe7-a25d-697279c0a2d1"), 3, null },
                    { new Guid("74783042-e786-4cac-805c-c06f901ac0a1"), new DateTime(2025, 2, 7, 11, 50, 49, 271, DateTimeKind.Utc).AddTicks(9377), "恋爱中的困惑与建议", "/public/icon/V2.0心理咨询.png", false, "恋爱关系", new Guid("352fb3d1-0946-4893-8742-19f0055980b2"), 1, null },
                    { new Guid("ab6ba5a9-9f30-4e30-bee2-7224e233dd26"), new DateTime(2025, 2, 7, 11, 50, 49, 271, DateTimeKind.Utc).AddTicks(9396), "考试压力与应对方法", "/public/icon/V2.0心理咨询.png", false, "考试焦虑", new Guid("fe69a2f2-5112-4f72-8cec-3e514b38ba55"), 1, null },
                    { new Guid("f1cfadf1-a203-4628-89fe-1462a478272d"), new DateTime(2025, 2, 7, 11, 50, 49, 271, DateTimeKind.Utc).AddTicks(9399), "学习方法与学习动力", "/public/icon/V2.0心理咨询.png", false, "学习困扰", new Guid("fe69a2f2-5112-4f72-8cec-3e514b38ba55"), 2, null }
                });
        }
    }
}
