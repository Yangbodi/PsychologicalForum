using System.ComponentModel.DataAnnotations;
using System.Net;
using Newtonsoft.Json;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Domain.Exceptions;
using ValidationException = PsychologicalForumManager.Domain.Exceptions.ValidationException;

namespace PsychologicalForum.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            IServiceProvider serviceProvider,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new ApiResponse<object>();
            var statusCode = HttpStatusCode.InternalServerError; // 默认500错误

            switch (exception)
            {
                case BusinessException businessException:
                    // 业务逻辑错误（如：密码错误、数据验证失败等）
                    statusCode = HttpStatusCode.BadRequest; // 400
                    response = ApiResponse<object>.Fail(
                        businessException.Message,
                        businessException.Code);
                    // 记录警告级别日志
                    _logger.LogWarning(exception, "业务逻辑错误: {Message}", exception.Message);
                    break;

                case UnauthorizedException unauthorizedException:
                    // 未授权错误（如：token无效、权限不足等）
                    statusCode = HttpStatusCode.Unauthorized; // 401
                    response = ApiResponse<object>.Fail(
                        unauthorizedException.Message ?? "未授权的访问",
                        (int)statusCode);
                    _logger.LogWarning(exception, "授权错误: {Message}", exception.Message);
                    break;

                case NotFoundException notFoundException:
                    // 资源未找到错误
                    statusCode = HttpStatusCode.NotFound; // 404
                    response = ApiResponse<object>.Fail(
                        notFoundException.Message ?? "请求的资源不存在",
                        (int)statusCode);
                    _logger.LogWarning(exception, "资源未找到: {Message}", exception.Message);
                    break;

                case ValidationException validationException:
                    // 数据验证错误
                    statusCode = HttpStatusCode.BadRequest; // 400
                    response = ApiResponse<object>.Fail(
                        validationException.Message,
                        (int)statusCode,
                        validationException.Errors); // 包含详细的验证错误信息
                    _logger.LogWarning(exception, "数据验证错误: {Message}", exception.Message);
                    break;

                default:
                    // 未预期的错误
                    response = ApiResponse<object>.Fail(
                        "服务器内部错误",
                        (int)statusCode);
                    // 记录错误级别日志
                    _logger.LogError(exception, "未处理的异常: {Message}", exception.Message);
                    break;
            }

            // 设置HTTP状态码
            context.Response.StatusCode = (int)statusCode;

            // 记录到数据库
            using (var scope = _serviceProvider.CreateScope())
            {
                var logService = scope.ServiceProvider.GetRequiredService<ILogService>();
                await logService.LogErrorAsync(exception, context);
            }

            // 返回JSON响应
            await context.Response.WriteAsync(JsonConvert.SerializeObject(response));
        }
    }
}