using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PsychologicalForumManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ForumSectionData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("693bae7e-703a-41d0-a9f5-189f39dc8f06"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("d48f50d2-6708-4fd7-b564-02f435bda478"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("e4e4cfd7-9b8e-43e5-9d4b-7f29e6c1ab95"));

            migrationBuilder.InsertData(
                table: "ForumSections",
                columns: new[] { "Id", "CreateTime", "Description", "IconUrl", "IsDeleted", "Name", "ParentId", "SortOrder", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("76e52ed3-8aec-40ba-ae75-c00d91907c3e"), new DateTime(2025, 2, 7, 4, 11, 8, 191, DateTimeKind.Utc).AddTicks(6346), "分享情感经历，探讨情感困扰与解决之道", "/icons/emotion.png", false, "情感世界", null, 2, null },
                    { new Guid("d2cb2a63-39d1-49be-a482-560ebcf96eb3"), new DateTime(2025, 2, 7, 4, 11, 8, 191, DateTimeKind.Utc).AddTicks(6343), "探讨个人成长、自我认知和心理健康话题", "/icons/growth.png", false, "心理成长", null, 1, null },
                    { new Guid("eb7304fb-f2ea-4f16-ad30-dd6a603e9837"), new DateTime(2025, 2, 7, 4, 11, 8, 191, DateTimeKind.Utc).AddTicks(6348), "学习困扰、考试焦虑、升学压力等话题交流", "/icons/study.png", false, "学业压力", null, 3, null },
                    { new Guid("0422e59c-076d-4374-8fb0-a1f8a34eb300"), new DateTime(2025, 2, 7, 4, 11, 8, 191, DateTimeKind.Utc).AddTicks(6377), "专业心理咨询交流与分享", "/icons/consult.png", false, "心理咨询", new Guid("d2cb2a63-39d1-49be-a482-560ebcf96eb3"), 3, null },
                    { new Guid("1ca575c5-688e-433e-ab4a-bcdd620ad763"), new DateTime(2025, 2, 7, 4, 11, 8, 191, DateTimeKind.Utc).AddTicks(6375), "学习调节情绪的方法和技巧", "/icons/emotion-manage.png", false, "情绪管理", new Guid("d2cb2a63-39d1-49be-a482-560ebcf96eb3"), 2, null },
                    { new Guid("3ecdf174-4183-46b9-90ed-9746609c1cf5"), new DateTime(2025, 2, 7, 4, 11, 8, 191, DateTimeKind.Utc).AddTicks(6406), "考试压力与应对方法", "/icons/exam.png", false, "考试焦虑", new Guid("eb7304fb-f2ea-4f16-ad30-dd6a603e9837"), 1, null },
                    { new Guid("41e7c42e-c4aa-443f-9518-5715896da9c5"), new DateTime(2025, 2, 7, 4, 11, 8, 191, DateTimeKind.Utc).AddTicks(6388), "恋爱中的困惑与建议", "/icons/love.png", false, "恋爱关系", new Guid("76e52ed3-8aec-40ba-ae75-c00d91907c3e"), 1, null },
                    { new Guid("d695ce72-ca75-4e6f-8694-4af75bc288d4"), new DateTime(2025, 2, 7, 4, 11, 8, 191, DateTimeKind.Utc).AddTicks(6393), "社交困扰与人际关系探讨", "/icons/social.png", false, "人际交往", new Guid("76e52ed3-8aec-40ba-ae75-c00d91907c3e"), 2, null },
                    { new Guid("e0ac6c69-55fc-4cb1-8cb3-d127b72d8e2d"), new DateTime(2025, 2, 7, 4, 11, 8, 191, DateTimeKind.Utc).AddTicks(6372), "认识自我，探索内心世界", "/icons/self.png", false, "自我认知", new Guid("d2cb2a63-39d1-49be-a482-560ebcf96eb3"), 1, null },
                    { new Guid("e962f02b-0e91-4fa7-91d6-11e2dc53a59c"), new DateTime(2025, 2, 7, 4, 11, 8, 191, DateTimeKind.Utc).AddTicks(6408), "学习方法与学习动力", "/icons/study-method.png", false, "学习困扰", new Guid("eb7304fb-f2ea-4f16-ad30-dd6a603e9837"), 2, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("0422e59c-076d-4374-8fb0-a1f8a34eb300"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("1ca575c5-688e-433e-ab4a-bcdd620ad763"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("3ecdf174-4183-46b9-90ed-9746609c1cf5"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("41e7c42e-c4aa-443f-9518-5715896da9c5"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("d695ce72-ca75-4e6f-8694-4af75bc288d4"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("e0ac6c69-55fc-4cb1-8cb3-d127b72d8e2d"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("e962f02b-0e91-4fa7-91d6-11e2dc53a59c"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("76e52ed3-8aec-40ba-ae75-c00d91907c3e"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("d2cb2a63-39d1-49be-a482-560ebcf96eb3"));

            migrationBuilder.DeleteData(
                table: "ForumSections",
                keyColumn: "Id",
                keyValue: new Guid("eb7304fb-f2ea-4f16-ad30-dd6a603e9837"));

            migrationBuilder.InsertData(
                table: "ForumSections",
                columns: new[] { "Id", "CreateTime", "Description", "IconUrl", "IsDeleted", "Name", "ParentId", "SortOrder", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("693bae7e-703a-41d0-a9f5-189f39dc8f06"), new DateTime(2025, 2, 7, 3, 56, 47, 221, DateTimeKind.Utc).AddTicks(7049), "分享压力管理技巧，交流减压经验", null, false, "压力疏导", null, 2, null },
                    { new Guid("d48f50d2-6708-4fd7-b564-02f435bda478"), new DateTime(2025, 2, 7, 3, 56, 47, 221, DateTimeKind.Utc).AddTicks(7047), "关注心理健康，提供专业帮助", null, false, "心理健康专区", null, 1, null },
                    { new Guid("e4e4cfd7-9b8e-43e5-9d4b-7f29e6c1ab95"), new DateTime(2025, 2, 7, 3, 56, 47, 221, DateTimeKind.Utc).AddTicks(7059), "探讨情感问题，分享情感经历", null, false, "情感交流", null, 3, null }
                });
        }
    }
}
