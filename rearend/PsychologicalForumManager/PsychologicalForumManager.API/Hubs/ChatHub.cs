using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Infrastructure.Data;
using PsychologicalForumManager.Infrastructure.Interfaces;
using System.Security.Claims;

namespace PsychologicalForumManager.API.Hubs
{
    /// <summary>
    /// SignalR聊天中心
    /// 用于处理实时通信和用户在线状态
    /// </summary>
    [Authorize]  // 添加授权特性
    public class ChatHub : Hub
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ChatHub> _logger;
        private readonly IChatService _chatService;
        private readonly ICurrentUserService _currentUserService;
        // 存储连接ID和用户ID的映射关系
        private static readonly Dictionary<string, string> _connections = new();

        public ChatHub(IServiceProvider serviceProvider, ILogger<ChatHub> logger, IChatService chatService, ICurrentUserService currentUserService)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _chatService = chatService;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// 当客户端连接时触发
        /// 这发生在用户打开网页或重新连接时
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            try
            {
                var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                _logger.LogInformation($"用户尝试连接 ConnectionId: {Context.ConnectionId}, UserId: {userId}");

                if (!string.IsNullOrEmpty(userId))
                {
                    _connections[Context.ConnectionId] = userId;

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var user = await dbContext.Users.FindAsync(Guid.Parse(userId));
                        if (user != null)
                        {
                            user.IsOnline = true;
                            user.LastLoginTime = DateTime.Now;
                            await dbContext.SaveChangesAsync();

                            _logger.LogInformation($"用户 {user.UserName} 已上线");
                            await Clients.All.SendAsync("UserOnline", new { userId, user.UserName });
                        }
                    }
                }
                else
                {
                    _logger.LogWarning("连接用户未认证");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OnConnectedAsync发生错误");
                throw;
            }

            await base.OnConnectedAsync();
        }

        /// <summary>
        /// 当客户端断开连接时触发
        /// 这发生在用户关闭网页、网络断开或者长时间无响应时
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            // 从连接字典中获取用户ID
            if (_connections.TryGetValue(Context.ConnectionId, out string userId))
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var user = await dbContext.Users.FindAsync(Guid.Parse(userId));
                    if (user != null)
                    {
                        user.IsOnline = false;
                        user.LastLoginTime = DateTime.Now;
                        await dbContext.SaveChangesAsync();

                        // 通知所有客户端该用户下线
                        await Clients.All.SendAsync("UserOffline", new { userId, user.UserName });
                    }
                }

                // 移除连接记录
                _connections.Remove(Context.ConnectionId);
            }
            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// 获取在线用户列表
        /// 客户端可以调用此方法获取当前在线用户
        /// </summary>
        public async Task<List<UserOnlineDto>> GetOnlineUsers()
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            return await dbContext.Users
                .Where(u => u.IsOnline)
                .Select(u => new UserOnlineDto
                {
                    UserId = u.Id,
                    UserName = u.UserName,
                    LastLoginTime = u.LastLoginTime
                })
                .ToListAsync();
        }


        /// <summary>
        /// 加入聊天室
        /// </summary>
        public async Task JoinRoom(string roomId)
        {
            var userId = _currentUserService.UserId;
            var roomGuid = Guid.Parse(roomId);

            // 将连接加入到组
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);

            // 记录用户加入聊天室
            await _chatService.JoinChatRoomAsync(roomGuid, (Guid)userId);

            // 获取当前在线人数
            var onlineCount = await _chatService.GetOnlineCountAsync(roomGuid);

            // 通知聊天室其他人
            await Clients.Group(roomId).SendAsync("UserJoined", new
            {
                userName = Context.User.Identity.Name,
                roomId = roomId,
                onlineCount = onlineCount
            });
        }

        /// <summary>
        /// 离开聊天室
        /// </summary>
        public async Task LeaveRoom(string roomId)
        {
            var userId = _currentUserService.UserId;
            var roomGuid = Guid.Parse(roomId);

            // 将连接从组中移除
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);

            // 记录用户离开聊天室
            await _chatService.LeaveChatRoomAsync(roomGuid, (Guid)userId);

            // 获取当前在线人数
            var onlineCount = await _chatService.GetOnlineCountAsync(roomGuid);

            // 通知聊天室其他人，同时发送更新后的在线人数
            await Clients.Group(roomId).SendAsync("UserLeft", new
            {
                userName = Context.User.Identity.Name,
                roomId = roomId,
                onlineCount = onlineCount
            });
        }


        /// <summary>
        /// 发送消息
        /// </summary>
        public async Task SendMessage(string roomId, string message, string messageType)
        {
            var userId = _currentUserService.UserId;
            var roomGuid = Guid.Parse(roomId);

            // 保存消息
            var chatMessage = await _chatService.SaveMessageAsync(roomGuid, (Guid)userId, message, messageType);

            // 广播消息给聊天室所有人
            await Clients.Group(roomId).SendAsync("ReceiveMessage", chatMessage);
        }
    }

    public class UserOnlineDto
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public DateTime? LastLoginTime { get; set; }
    }
}
