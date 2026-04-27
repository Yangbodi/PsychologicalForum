using Microsoft.Extensions.DependencyInjection;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application
{
    /// <summary>
    /// Application层的依赖注入配置
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // 注册应用服务
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ILogService, LogService>();
            // 在ConfigureServices中添加
            services.AddScoped<IForumService, ForumService>();
            services.AddScoped<IFtpService, FtpService>();
            services.AddScoped<IMoodService, MoodService>();
            services.AddScoped<IChatService, ChatService>();
            services.AddScoped<IVideoService, VideoService>();
            services.AddMemoryCache(); // 添加内存缓存服务，用于存储在线用户信息
            // ... 其他服务注册

            return services;
        }
    }
}
