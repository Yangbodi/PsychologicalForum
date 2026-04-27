using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PsychologicalForum.API.Middleware;
using PsychologicalForumManager.API.Extensions;
using PsychologicalForumManager.API.Hubs;
using PsychologicalForumManager.API.Middleware;
using PsychologicalForumManager.Application;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Application.Services;
using PsychologicalForumManager.Infrastructure;
using PsychologicalForumManager.Infrastructure.Config;
using PsychologicalForumManager.Infrastructure.Data;
using PsychologicalForumManager.Infrastructure.Data.Seeds;
using PsychologicalForumManager.Infrastructure.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
// 添加Swagger服务
builder.Services.AddSwaggerServices();

var sqlconnection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlServerOptionsAction: sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        }));

// 添加JWT配置
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));


// 添加JWT认证
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]))
        };
        // 添加SignalR的JWT事件处理
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/chatHub"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            },
            OnChallenge = async context =>
            {
                // 阻止默认的响应
                context.HandleResponse();

                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";

                var response = ApiResponse<string>.Fail("请先登录!", 401);
                await context.Response.WriteAsJsonAsync(response);
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";

                var response = ApiResponse<string>.Fail("没有权限访问!", 403);
                await context.Response.WriteAsJsonAsync(response);
            }
        };
    });

// 添加服务
builder.Services.AddHttpContextAccessor();

// 添加SignalR服务
builder.Services.AddSignalR();


// 添加用户状态清理服务
builder.Services.AddHostedService<UserStatusCleanupService>();
builder.Services.Configure<FtpSettings>(builder.Configuration.GetSection("FtpSettings"));
// 添加CORS服务
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("http://127.0.0.1:5500", "http://localhost:5173")  // 明确指定允许的源
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();  // 允许凭证
    });
});

// 添加Application层服务
builder.Services.AddApplication();
// 添加基础设施层服务
builder.Services.AddInfrastructure(builder.Configuration);
var app = builder.Build();

// 使用Swagger中间件
app.UseSwaggerMiddleware(app.Environment);

app.UseHttpsRedirection();

// 正确的中间件顺序
app.UseRouting();            // 1. 路由
app.UseCors();              // 2. CORS必须在UseRouting之后，UseAuthorization之前
app.UseAuthentication();     // 3. 认证
app.UseAuthorization();      // 4. 授权

// 全局异常处理中间件
app.UseMiddleware<GlobalExceptionMiddleware>();

// 用户活动中间件
app.UseMiddleware<UserActivityMiddleware>();

// 端点配置必须在最后
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
    endpoints.MapHub<ChatHub>("/chatHub");
});

// 添加数据初始化
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();
        ChatRoomSeed.Initialize(context);
        ForumSectionSeed.Initialize(context);
        AnnouncementSeed.Initialize(context);
        MoodRecordSeed.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "初始化数据库时发生错误");
    }
}

app.Run();
