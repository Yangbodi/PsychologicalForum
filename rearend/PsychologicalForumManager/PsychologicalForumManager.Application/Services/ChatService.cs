using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PsychologicalForumManager.Application.Dtos.Chat;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Domain.Entities;
using PsychologicalForumManager.Domain.Exceptions;
using PsychologicalForumManager.Infrastructure.Data;
using PsychologicalForumManager.Infrastructure.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Services
{
    public class ChatService : IChatService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private const string OnlineUsersCacheKey = "ChatRoom_OnlineUsers_";
        private readonly SensitiveWordFilter _sensitiveWordFilter;
        private readonly SensitiveWordFilter _englishFilter;

        public ChatService(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;

            // 初始化敏感词过滤器
            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var chineseWords = File.ReadAllLines(
                Path.Combine(basePath, "Resources", "SensitiveWords", "chinese.txt"),
                Encoding.UTF8
            );
            _sensitiveWordFilter = new SensitiveWordFilter(chineseWords);

            // 加载英文敏感词
            var englishPath = Path.Combine(basePath, "Resources", "SensitiveWords", "english.txt");

            var englishWords = File.ReadAllLines(englishPath, Encoding.UTF8)
                .Where(line => !string.IsNullOrWhiteSpace(line) && !line.StartsWith("#"))
                .Select(line => line.Trim().ToLower())
                .ToArray();

            _englishFilter = new SensitiveWordFilter(englishWords);

        }

        /// <summary>
        /// 获取所有聊天室列表
        /// </summary>
        public async Task<List<ChatRoomDto>> GetAllChatRoomsAsync()
        {
            var rooms = await _context.ChatRooms
                .Include(r => r.Creator)
                .Include(r => r.Members)
                    .ThenInclude(m => m.User)
                .Where(r => !r.IsDeleted)
                .OrderByDescending(r => r.CreateTime)
                .Select(r => new ChatRoomDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description,
                    CreatorNickName = r.Creator.NickName,
                    TotalCount = r.Members.Count,
                    CreateTime = r.CreateTime
                })
                .ToListAsync();

            // 获取每个聊天室的在线人数
            foreach (var room in rooms)
            {
                room.OnlineCount = await GetOnlineCountAsync(room.Id);
            }

            return rooms;
        }

        /// <summary>
        /// 获取聊天室历史消息
        /// </summary>
        public async Task<PagedList<ChatMessageDto>> GetChatHistoryAsync(Guid roomId, int pageIndex = 1, int pageSize = 20)
        {
            var query = _context.ChatMessages
                .Include(m => m.Sender)
                .Where(m => m.ChatRoomId == roomId && !m.IsDeleted)
                .OrderByDescending(m => m.SendTime);

            var totalCount = await query.CountAsync();

            var messages = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new ChatMessageDto
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    SenderNickName = m.Sender.NickName,
                    SenderAvatar = m.Sender.AvatarUrl,
                    Content = m.Content,
                    SendTime = m.SendTime,
                    MessageType = m.MessageType
                })
                .ToListAsync();

            return new PagedList<ChatMessageDto>(messages, totalCount, pageIndex, pageSize);
        }

        /// <summary>
        /// 加入聊天室
        /// </summary>
        public async Task JoinChatRoomAsync(Guid roomId, Guid userId)
        {
            var room = await _context.ChatRooms
                .Include(r => r.Members)
                .FirstOrDefaultAsync(r => r.Id == roomId && !r.IsDeleted);

            if (room == null)
                throw new BusinessException("聊天室不存在");

            // 检查是否已经是成员
            if (!room.Members.Any(m => m.UserId == userId))
            {
                var member = new ChatRoomMember
                {
                    ChatRoomId = roomId,
                    UserId = userId,
                    JoinTime = DateTime.Now
                };

                _context.ChatRoomMembers.Add(member);
                await _context.SaveChangesAsync();
            }

            // 添加到在线用户缓存
            var cacheKey = $"{OnlineUsersCacheKey}{roomId}";
            var onlineUsers = _cache.GetOrCreate<HashSet<Guid>>(cacheKey, entry =>
            {
                entry.SlidingExpiration = TimeSpan.FromHours(1);
                return new HashSet<Guid>();
            });

            onlineUsers.Add(userId);
        }

        /// <summary>
        /// 离开聊天室
        /// </summary>
        public async Task LeaveChatRoomAsync(Guid roomId, Guid userId)
        {
            // 从在线用户缓存中移除
            var cacheKey = $"{OnlineUsersCacheKey}{roomId}";
            if (_cache.TryGetValue<HashSet<Guid>>(cacheKey, out var onlineUsers))
            {
                onlineUsers.Remove(userId);
            }
        }

        /// <summary>
        /// 获取聊天室在线人数
        /// </summary>
        public async Task<int> GetOnlineCountAsync(Guid roomId)
        {
            var cacheKey = $"{OnlineUsersCacheKey}{roomId}";
            var onlineUsers = _cache.GetOrCreate<HashSet<Guid>>(cacheKey, entry =>
            {
                entry.SlidingExpiration = TimeSpan.FromHours(1);
                return new HashSet<Guid>();
            });

            return onlineUsers.Count;
        }

        /// <summary>
        /// 保存聊天消息
        /// </summary>
        public async Task<ChatMessageDto> SaveMessageAsync(Guid roomId, Guid senderId, string content, string messageType)
        {
            // 验证用户是否是聊天室成员
            var isMember = await _context.ChatRoomMembers
                .AnyAsync(m => m.ChatRoomId == roomId && m.UserId == senderId);

            if (!isMember)
                throw new BusinessException("您不是该聊天室的成员");


            // 过滤消息内容
            var filteredMessage = content.Trim();


            if (messageType == "text")
            {
                // 过滤消息内容
                filteredMessage = _englishFilter.Filter(content.Trim());

                filteredMessage = _sensitiveWordFilter.Filter(filteredMessage.Trim());
            }


            var message = new ChatMessage
            {
                ChatRoomId = roomId,
                SenderId = senderId,
                Content = filteredMessage,
                SendTime = DateTime.Now,
                MessageType = messageType
            };

            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();

            // 获取发送者信息
            var sender = await _context.Users.FindAsync(senderId);

            return new ChatMessageDto
            {
                Id = message.Id,
                SenderId = senderId,
                SenderNickName = sender.NickName,
                SenderAvatar = sender.AvatarUrl,
                Content = message.Content,
                SendTime = message.SendTime,
                MessageType = message.MessageType
            };
        }
    }
}
