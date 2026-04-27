using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Domain.Entities;
using PsychologicalForumManager.Infrastructure.Config;
using PsychologicalForumManager.Infrastructure.Data;
using PsychologicalForumManager.Domain.Exceptions;
using PsychologicalForumManagerManager.Application.Dtos.Auth;
using Microsoft.EntityFrameworkCore;
using PsychologicalForumManager.Domain.Constants;
using PsychologicalForumManager.Application.Dtos.Auth;
using PsychologicalForumManager.Infrastructure.Interfaces;
using PsychologicalForumManager.Infrastructure.Utils;

namespace PsychologicalForumManager.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtSettings _jwtSettings;
        private readonly ICurrentUserService _currentUserService;
        private readonly Infrastructure.Interfaces.IEmailService _emailService;

        public AuthService(
            ApplicationDbContext context,
            IOptions<JwtSettings> jwtSettings,
            ICurrentUserService currentUserService,
            Infrastructure.Interfaces.IEmailService emailService)
        {
            _context = context;
            _jwtSettings = jwtSettings.Value;
            _currentUserService = currentUserService;
            _emailService = emailService;
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request">登录请求，包含账号和密码</param>
        /// <returns>JWT令牌</returns>
        /// <exception cref="BusinessException">当登录失败时抛出</exception>
        public async Task<string> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.UserName == request.Account || u.Email == request.Account);

            if (user == null)
                throw new BusinessException("用户名或密码错误");

            if (user.LastLoginTime is null && request.Account == "admin")
            {
                // 种子数据添加的管理员需要对密码进行加密123456
                var pwd = HashPassword(user.Password);
                user.Password = pwd;
            }
            else
            {
                if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                    throw new BusinessException("用户名或密码错误");
            }

            if (!user.EmailConfirmed)
                throw new BusinessException("请先验证您的邮箱后再登录");

            if (user.Status == UserStatus.Disabled)
                throw new BusinessException("账号已被禁用", 403);

            // 更新最后登录时间和在线状态
            user.LastLoginTime = DateTime.Now;
            user.IsOnline = true;
            await _context.SaveChangesAsync();

            return GenerateJwtToken(user);
        }

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="request">注册请求，包含用户名、密码、邮箱等信息</param>
        /// <returns>注册是否成功</returns>
        /// <exception cref="BusinessException">当用户名或邮箱已存在时抛出</exception>
        public async Task<bool> RegisterAsync(RegisterRequest request)
        {
            if (await _context.Users.AnyAsync(u => u.UserName == request.UserName))
                throw new BusinessException("用户名已存在");

            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                throw new BusinessException("邮箱已被注册");

            var emailConfirmationToken = SecurityKeyGenerator.GenerateToken();

            var user = new User
            {
                UserName = request.UserName,
                Password = HashPassword(request.Password),
                Email = request.Email,
                NickName = request.NickName ?? request.UserName,
                AvatarUrl = AvatarConstants.GetRandomAvatar(),
                Role = UserRole.User,
                Status = UserStatus.Normal,
                EmailConfirmed = false,
                EmailConfirmationToken = emailConfirmationToken,
                EmailConfirmationTokenExpires = DateTime.UtcNow.AddHours(24)
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            // 发送验证邮件
            var emailBody = EmailBody.RegisterBody(user.UserName, emailConfirmationToken);

            await _emailService.SendEmailAsync(
                request.Email,
                "【心理论坛】请验证您的邮箱",
                emailBody);

            return true;
        }

        /// <summary>
        /// 生成JWT令牌
        /// </summary>
        /// <param name="user">用户信息</param>
        /// <returns>JWT令牌字符串</returns>
        private string GenerateJwtToken(User user)
        {
            // 1. 创建身份声明（Claims）
            // Claims是JWT的负载部分，包含了用户的身份信息
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),  // 用户唯一标识
                new Claim(ClaimTypes.Name, user.UserName),                 // 用户名
                new Claim(ClaimTypes.Email, user.Email),                   // 电子邮件
                new Claim(ClaimTypes.Role, user.Role.ToString())          // 用户角色
            };

            // 2. 准备加密密钥
            // 从配置中获取密钥字符串并转换为字节数组
            var keyBytes = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey);

            // 验证密钥长度是否满足要求（至少32字节/256位）
            if (keyBytes.Length < 32)
            {
                throw new ArgumentException("JWT密钥长度不足：必须至少为32字节(256位)");
            }

            // 3. 创建加密密钥对象
            // SymmetricSecurityKey用于JWT的签名和验证
            var key = new SymmetricSecurityKey(keyBytes);

            // 4. 创建签名凭证
            // 使用HS256(HMAC-SHA256)算法进行签名
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 5. 设置Token过期时间
            var expires = DateTime.Now.AddMinutes(_jwtSettings.ExpirationMinutes);

            // 6. 创建JWT Token
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,          // 令牌发行者
                audience: _jwtSettings.Audience,       // 令牌接收者
                claims: claims,                        // 身份声明
                expires: expires,                      // 过期时间
                signingCredentials: credentials        // 签名凭证
            );

            // 7. 将JWT Token序列化为字符串
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// 对密码进行哈希处理
        /// </summary>
        /// <param name="password">原始密码</param>
        /// <returns>哈希后的密码</returns>
        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt(12));
        }

        /// <summary>
        /// 获取当前登录用户信息
        /// </summary>
        /// <returns>用户详细信息</returns>
        /// <exception cref="UnauthorizedException">当用户未登录时抛出</exception>
        /// <exception cref="NotFoundException">当用户不存在时抛出</exception>
        public async Task<UserInfoResponse> GetCurrentUserInfoAsync()
        {
            if (!_currentUserService.IsAuthenticated)
                throw new UnauthorizedException();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == _currentUserService.UserId);
            if (user == null)
                throw new NotFoundException("用户不存在");

            return new UserInfoResponse
            {
                UserId = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role.ToString(),
                AvatarUrl = user.AvatarUrl,
                NickName = user.NickName,
                LastLoginTime = user.LastLoginTime,
                IsOnline = user.IsOnline
            };
        }

        /// <summary>
        /// 重置用户密码
        /// </summary>
        /// <param name="email">用户邮箱</param>
        /// <returns>重置密码邮件是否发送成功</returns>
        /// <exception cref="BusinessException">当邮箱未注册时抛出</exception>
        public async Task<bool> ResetPasswordAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                throw new BusinessException("该邮箱未注册");

            // 生成重置密码的令牌
            var resetToken = GenerateResetToken();

            // 更新用户的重置令牌和过期时间
            user.ResetPasswordToken = resetToken;
            user.ResetPasswordTokenExpires = DateTime.UtcNow.AddHours(24);

            await _context.SaveChangesAsync();

            // 发送重置密码邮件
            var emailBody = EmailBody.ResetPasswordBody(user.UserName, resetToken);
            await _emailService.SendEmailAsync(
                email,
                "【心理论坛】重置密码",
                emailBody);

            return true;
        }

        private string GenerateResetToken()
        {
            // 生成一个随机的重置令牌
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                .Replace("/", "_")
                .Replace("+", "-")
                .Replace("=", "");
        }

        /// <summary>
        /// 验证用户邮箱
        /// </summary>
        /// <param name="token">邮箱验证令牌</param>
        /// <returns>验证是否成功</returns>
        public async Task<bool> ConfirmEmailAsync(string token)
        {
            // 查找具有匹配令牌且令牌未过期的用户
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.EmailConfirmationToken == token &&
                u.EmailConfirmationTokenExpires > DateTime.UtcNow);

            if (user == null)
                throw new BusinessException("无效的验证链接或链接已过期");

            if (user.EmailConfirmed)
                throw new BusinessException("邮箱已经验证过了");

            // 更新用户邮箱验证状态
            user.EmailConfirmed = true;
            user.EmailConfirmationToken = null;
            user.EmailConfirmationTokenExpires = null;

            await _context.SaveChangesAsync();
            return true;
        }


        /// <summary>
        /// 执行重置密码
        /// </summary>
        /// <param name="request">重置密码请求</param>
        /// <returns>重置是否成功</returns>
        /// <exception cref="BusinessException">当令牌无效或密码不匹配时抛出</exception>
        public async Task<bool> ExecuteResetPasswordAsync(ResetPasswordRequest request)
        {
            if (string.IsNullOrEmpty(request.Token))
                throw new BusinessException("重置令牌不能为空");

            if (request.NewPassword != request.ConfirmPassword)
                throw new BusinessException("两次输入的密码不一致");

            // 查找具有匹配令牌且令牌未过期的用户
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.ResetPasswordToken == request.Token &&
                u.ResetPasswordTokenExpires > DateTime.UtcNow);

            if (user == null)
                throw new BusinessException("无效的重置链接或链接已过期");

            // 更新密码
            user.Password = HashPassword(request.NewPassword);

            // 清除重置令牌
            user.ResetPasswordToken = null;
            user.ResetPasswordTokenExpires = null;

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// 删除用户（硬删除）
        /// </summary>
        public async Task DeleteUserAsync(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                throw new BusinessException("用户不存在");

            // 检查是否是管理员
            if (user.Role == UserRole.Admin)
                throw new BusinessException("不能删除管理员账号");

            // 1. 删除点赞记录（无外键依赖，可以直接删除）
            await _context.PostLikes
                .Where(l => l.UserId == userId)
                .ExecuteDeleteAsync();

            await _context.CommentLikes
                .Where(l => l.UserId == userId)
                .ExecuteDeleteAsync();

            // 2. 删除聊天室成员记录（无外键依赖，可以直接删除）
            await _context.ChatRoomMembers
                .Where(m => m.UserId == userId)
                .ExecuteDeleteAsync();

            // 3. 删除聊天消息
            await _context.ChatMessages
                .Where(m => m.SenderId == userId)
                .ExecuteDeleteAsync();

            // 5. 删除评论（需要先删除子评论）
            var comments = await _context.Comments
                .Where(c => c.AuthorId == userId)
                .ToListAsync();

            foreach (var comment in comments)
            {
                // 先删除评论的点赞记录
                await _context.CommentLikes
                    .Where(l => l.CommentId == comment.Id)
                    .ExecuteDeleteAsync();

                // 递归删除子评论
                await DeleteCommentTreeAsync(comment.Id);
            }

            // 删除用户的评论
            await _context.Comments
                .Where(c => c.AuthorId == userId)
                .ExecuteDeleteAsync();

            // 6. 删除帖子
            var posts = await _context.Posts
                .Where(p => p.AuthorId == userId)
                .ToListAsync();

            foreach (var post in posts)
            {
                // 删除帖子的所有评论的点赞记录
                await _context.CommentLikes
                    .Where(l => l.Comment.PostId == post.Id)
                    .ExecuteDeleteAsync();

                // 删除帖子的所有评论
                await _context.Comments
                    .Where(c => c.PostId == post.Id)
                    .ExecuteDeleteAsync();

                // 删除帖子的点赞记录
                await _context.PostLikes
                    .Where(l => l.PostId == post.Id)
                    .ExecuteDeleteAsync();
            }

            // 删除帖子
            await _context.Posts
                .Where(p => p.AuthorId == userId)
                .ExecuteDeleteAsync();

            // 7. 删除心情记录
            await _context.MoodRecords
                .Where(m => m.UserId == userId)
                .ExecuteDeleteAsync();

            // 8. 最后删除用户
            await _context.Users
                .Where(u => u.Id == userId)
                .ExecuteDeleteAsync();
        }


        public async Task<UserStatsDto> GetUserStatsAsync()
        {
            var userId = _currentUserService.UserId;
            // 获取用户的帖子数和获得的点赞数
            var postStats = await _context.Posts
                .Where(p => p.AuthorId == userId && !p.IsDeleted)
                .GroupBy(p => p.AuthorId)
                .Select(g => new
                {
                    PostCount = g.Count(),
                    LikeCount = g.Sum(p => p.LikeCount)
                })
                .FirstOrDefaultAsync() ?? new { PostCount = 0, LikeCount = 0 };

            // 获取回复数
            var replyCount = await _context.Comments
                .CountAsync(c => c.AuthorId == userId && !c.IsDeleted);

            // 获取用户经验值
            var user = await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => new { u.Experience })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                throw new BusinessException("用户不存在");
            }

            // 计算等级（可以根据需求调整等级计算规则）
            var level = CalculateLevel(user.Experience);
            var nextLevelExp = CalculateNextLevelExperience(level);

            return new UserStatsDto
            {
                PostCount = postStats.PostCount,
                ReplyCount = replyCount,
                LikeCount = postStats.LikeCount,
                Experience = user.Experience,
                Level = level,
                NextLevelExperience = nextLevelExp - user.Experience
            };
        }

        /// <summary>
        /// 计算用户等级
        /// </summary>
        private int CalculateLevel(int experience)
        {
            if (experience < UserLevelConstants.Level2Experience)
                return 1;
            if (experience < UserLevelConstants.Level3Experience)
                return 2;
            if (experience < UserLevelConstants.Level4Experience)
                return 3;
            if (experience < UserLevelConstants.Level5Experience)
                return 4;
            if (experience < UserLevelConstants.Level6Experience)
                return 5;

            return 6; // 最高6级
        }

        /// <summary>
        /// 计算下一级所需总经验值
        /// </summary>
        private int CalculateNextLevelExperience(int currentLevel)
        {
            return currentLevel switch
            {
                1 => UserLevelConstants.Level2Experience,
                2 => UserLevelConstants.Level3Experience,
                3 => UserLevelConstants.Level4Experience,
                4 => UserLevelConstants.Level5Experience,
                5 => UserLevelConstants.Level6Experience,
                _ => UserLevelConstants.Level6Experience // 已是最高级
            };
        }

        /// <summary>
        /// 递归删除评论树
        /// </summary>
        private async Task DeleteCommentTreeAsync(Guid commentId)
        {
            // 获取所有子评论
            var children = await _context.Comments
                .Where(c => c.ParentId == commentId)
                .ToListAsync();

            foreach (var child in children)
            {
                // 先删除子评论的点赞记录
                await _context.CommentLikes
                    .Where(l => l.CommentId == child.Id)
                    .ExecuteDeleteAsync();

                // 递归删除子评论的子评论
                await DeleteCommentTreeAsync(child.Id);

                // 删除子评论
                await _context.Comments
                    .Where(c => c.Id == child.Id)
                    .ExecuteDeleteAsync();
            }
        }
    }
}