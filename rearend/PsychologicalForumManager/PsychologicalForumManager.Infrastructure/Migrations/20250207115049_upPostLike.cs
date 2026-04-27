using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PsychologicalForumManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class upPostLike : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_ForumSections_SectionId",
                table: "Posts");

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

            migrationBuilder.CreateTable(
                name: "PostLikes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PostId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostLikes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PostLikes_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PostLikes_Users_UserId",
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

            migrationBuilder.CreateIndex(
                name: "IX_PostLikes_PostId_UserId",
                table: "PostLikes",
                columns: new[] { "PostId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PostLikes_UserId",
                table: "PostLikes",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_ForumSections_SectionId",
                table: "Posts",
                column: "SectionId",
                principalTable: "ForumSections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Posts_ForumSections_SectionId",
                table: "Posts");

            migrationBuilder.DropTable(
                name: "PostLikes");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_ForumSections_SectionId",
                table: "Posts",
                column: "SectionId",
                principalTable: "ForumSections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
