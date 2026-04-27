using PsychologicalForumManager.Application.Models;
using System.Net;
using System.Security.Authentication;

namespace PsychologicalForumManager.API.Middlewares
{
    /// <summary>
    /// 认证中间件
    /// </summary>
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex) when (
                ex is AuthenticationException ||
                context.Response.StatusCode == (int)HttpStatusCode.Unauthorized)
            {
                context.Response.StatusCode = (int)HttpStatusCode.OK;
                context.Response.ContentType = "application/json";

                var response = ApiResponse<string>.Fail("请先登录!", 401);
                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}
