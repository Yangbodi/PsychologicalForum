using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PsychologicalForumManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpComm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments");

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

            migrationBuilder.DropColumn(
                name: "IsAnonymous",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "Comments");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Comments",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "AuthorId",
                table: "Comments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ReplyToUserId",
                table: "Comments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_AuthorId",
                table: "Comments",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ReplyToUserId",
                table: "Comments",
                column: "ReplyToUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_AuthorId",
                table: "Comments",
                column: "AuthorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_ReplyToUserId",
                table: "Comments",
                column: "ReplyToUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users_AuthorId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users_ReplyToUserId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Comments_AuthorId",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Comments_ReplyToUserId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "AuthorId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "ReplyToUserId",
                table: "Comments");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Comments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAnonymous",
                table: "Comments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "Comments",
                type: "int",
                nullable: false,
                defaultValue: 0);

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

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
