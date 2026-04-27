using Microsoft.AspNetCore.Http;

namespace PsychologicalForumManager.Application.Interfaces
{
    public interface ILogService
    {
        Task LogInformationAsync(string message, string category = "System");
        Task LogWarningAsync(string message, string category = "System");
        Task LogErrorAsync(Exception ex, HttpContext context = null);
        Task LogRequestAsync(HttpContext context, string category = "Request");
    }
}