using PsychologicalForumManager.Infrastructure.Data;
using System.Security.Claims;

namespace PsychologicalForumManager.API.Middleware
{
    /// <summary>
    /// 用户活动监控中间件
    /// 用于跟踪用户的HTTP请求活动
    /// </summary>
    public class UserActivityMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceProvider _serviceProvider;
        // 设置5分钟的活动超时时间
        private static readonly TimeSpan ActivityTimeout = TimeSpan.FromMinutes(5);

        public UserActivityMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
        {
            _next = next;
            _serviceProvider = serviceProvider;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var user = await dbContext.Users.FindAsync(Guid.Parse(userId));
                    if (user != null)
                    {
                        // 如果用户之前是离线状态，或者最后活动时间超过了超时时间，则更新状态
                        if (!user.IsOnline || (DateTime.Now - user.LastLoginTime) > ActivityTimeout)
                        {
                            user.IsOnline = true;
                            user.LastLoginTime = DateTime.Now;
                            await dbContext.SaveChangesAsync();
                        }
                    }
                }
            }

            await _next(context);
        }
    }

    // 扩展方法
    public static class UserActivityMiddlewareExtensions
    {
        public static IApplicationBuilder UseUserActivity(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserActivityMiddleware>();
        }
    }
}
