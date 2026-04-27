

using PsychologicalForumManager.Application.Interfaces;

namespace PsychologicalForum.API.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceProvider _serviceProvider;

        public RequestLoggingMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
        {
            _next = next;
            _serviceProvider = serviceProvider;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // 创建作用域来解析 scoped 服务
                using (var scope = _serviceProvider.CreateScope())
                {
                    var logService = scope.ServiceProvider.GetRequiredService<ILogService>();
                    // 记录请求日志
                    await logService.LogRequestAsync(context);
                }

                // 继续处理请求
                await _next(context);
            }
            catch
            {
                // 异常已经由全局异常处理中间件处理
                throw;
            }
        }
    }

    // 扩展方法，方便在Program.cs中使用
    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestLoggingMiddleware>();
        }
    }
}
