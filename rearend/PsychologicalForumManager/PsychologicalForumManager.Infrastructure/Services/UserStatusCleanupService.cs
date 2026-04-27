using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PsychologicalForumManager.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Infrastructure.Services
{
    /// <summary>
    /// 用户状态清理服务
    /// 定期检查并更新长时间未活动用户的状态
    /// </summary>
    public class UserStatusCleanupService : IHostedService, IDisposable
    {
        private readonly IServiceProvider _services;
        private Timer _timer;
        // 每5分钟执行一次清理
        private static readonly TimeSpan CleanupInterval = TimeSpan.FromMinutes(5);
        // 15分钟没有活动则认为用户离线
        private static readonly TimeSpan OfflineThreshold = TimeSpan.FromMinutes(15);

        public UserStatusCleanupService(IServiceProvider services)
        {
            _services = services;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            // 启动定时器，立即执行第一次，然后每隔CleanupInterval执行一次
            _timer = new Timer(DoCleanup, null, TimeSpan.Zero, CleanupInterval);
            return Task.CompletedTask;
        }

        private async void DoCleanup(object state)
        {
            using var scope = _services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var offlineThreshold = DateTime.Now.Subtract(OfflineThreshold);
            // 查找所有标记为在线但超过离线阈值的用户
            var onlineUsers = await context.Users
                .Where(u => u.IsOnline && u.LastLoginTime < offlineThreshold)
                .ToListAsync();

            foreach (var user in onlineUsers)
            {
                user.IsOnline = false;
            }

            await context.SaveChangesAsync();
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
