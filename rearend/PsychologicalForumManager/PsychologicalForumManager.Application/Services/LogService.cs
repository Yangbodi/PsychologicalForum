using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Domain.Entities;
using PsychologicalForumManager.Domain.Enums;
using PsychologicalForumManager.Infrastructure.Data;
using System.Security.Claims;

namespace PsychologicalForumManager.Application.Services
{
    public class LogService : ILogService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogInformationAsync(string message, string category = "System")
        {
            await CreateLogAsync(message, LogLevel.Information, category);
        }

        public async Task LogWarningAsync(string message, string category = "System")
        {
            await CreateLogAsync(message, LogLevel.Warning, category);
        }

        public async Task LogErrorAsync(Exception ex, HttpContext context = null)
        {
            context ??= _httpContextAccessor.HttpContext;

            var errorLog = new ErrorLog
            {
                Message = ex.Message,
                StackTrace = ex.StackTrace,
                Source = ex.Source,
                ExceptionType = ex.GetType().Name,
                CreatedAt = DateTime.Now,
                // 从context中获取额外信息
                RequestPath = context?.Request?.Path,
                RequestMethod = context?.Request?.Method,
                UserAgent = context?.Request?.Headers["User-Agent"],
                UserIp = context?.Connection?.RemoteIpAddress?.ToString(),
                UserId = context?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            };

            await _context.ErrorLogs.AddAsync(errorLog);
            await _context.SaveChangesAsync();
        }

        public async Task LogRequestAsync(HttpContext context, string category = "Request")
        {
            var request = context.Request;
            var requestParams = new Dictionary<string, string>();

            // 获取请求参数
            foreach (var key in request.Query.Keys)
            {
                requestParams[key] = request.Query[key];
            }

            if (request.HasFormContentType)
            {
                foreach (var key in request.Form.Keys)
                {
                    requestParams[key] = request.Form[key];
                }
            }

            var log = new SystemLog
            {
                Level = LogLevel.Information,
                Category = category,
                Message = $"HTTP {request.Method} {request.Path}",
                RequestPath = request.Path,
                RequestMethod = request.Method,
                RequestParams = JsonConvert.SerializeObject(requestParams),
                IpAddress = GetClientIpAddress(context),
                UserAgent = request.Headers["User-Agent"].ToString(),
                UserId = GetCurrentUserId()
            };

            _context.SystemLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        private async Task CreateLogAsync(string message, LogLevel level, string category, string exception = null)
        {
            var log = new SystemLog
            {
                Level = level,
                Category = category,
                Message = message,
                Exception = exception,
                IpAddress = GetClientIpAddress(_httpContextAccessor.HttpContext),
                UserId = GetCurrentUserId()
            };

            _context.SystemLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        private string GetClientIpAddress(HttpContext context)
        {
            return context?.Connection?.RemoteIpAddress?.ToString();
        }

        private Guid? GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : null;
        }
    }
}