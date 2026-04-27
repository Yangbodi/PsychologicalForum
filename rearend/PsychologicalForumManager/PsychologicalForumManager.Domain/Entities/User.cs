using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using PsychologicalForumManager.Domain.Enums;

namespace PsychologicalForumManager.Domain.Entities
{
    public class User : BaseEntity
    {
        public User()
        {
            Level = 1;
        }
        /// <summary>
        /// 用户名
        /// </summary>
        [Required]
        [StringLength(50)]
        public string UserName { get; set; }

        /// <summary>
        /// 密码（需要加密存储）
        /// </summary>
        [Required]
        public string Password { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        [StringLength(50)]
        public string NickName { get; set; }

        /// <summary>
        /// 头像URL
        /// </summary>
        public string AvatarUrl { get; set; }

        /// <summary>
        /// 用户状态（0-正常，1-禁用）
        /// </summary>
        public UserStatus Status { get; set; }

        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime? LastLoginTime { get; set; }

        /// <summary>
        /// 在线状态（用于聊天功能）
        /// </summary>
        public bool IsOnline { get; set; }

        /// <summary>
        /// 用户角色（普通用户、管理员等）
        /// </summary>
        public UserRole Role { get; set; }

        /// <summary>
        /// 用户发布的帖子
        /// </summary>
        public virtual ICollection<Post> Posts { get; set; }

        /// <summary>
        /// 用户的评论
        /// </summary>
        public virtual ICollection<Comment> Comments { get; set; }

        /// <summary>
        /// 用户的心情记录
        /// </summary>
        public virtual ICollection<MoodRecord> MoodRecords { get; set; }

        /// <summary>
        /// 重置密码令牌
        /// </summary>
        public string? ResetPasswordToken { get; set; }

        /// <summary>
        /// 重置密码令牌过期时间
        /// </summary>
        public DateTime? ResetPasswordTokenExpires { get; set; }

        /// <summary>
        /// 邮箱是否已验证
        /// 用于控制用户是否可以登录，只有验证过邮箱的用户才能登录
        /// </summary>
        public bool EmailConfirmed { get; set; }

        /// <summary>
        /// 邮箱验证令牌
        /// 用于验证邮箱时的唯一标识，发送到用户邮箱中
        /// </summary>
        public string? EmailConfirmationToken { get; set; }

        /// <summary>
        /// 邮箱验证令牌过期时间
        /// 验证令牌的有效期，默认24小时
        /// </summary>
        public DateTime? EmailConfirmationTokenExpires { get; set; }

        /// <summary>
        /// 用户等级
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 经验值
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// 用户标签（用逗号分隔）
        /// 例如：情绪管理,压力缓解,人际关系
        /// </summary>
        [StringLength(200)]
        public string? Tags { get; set; }

        /// <summary>
        /// 发帖数量
        /// </summary>
        public int PostCount { get; set; }

        /// <summary>
        /// 评论数量
        /// </summary>
        public int CommentCount { get; set; }

        /// <summary>
        /// 获得的点赞数
        /// </summary>
        public int ReceivedLikes { get; set; }
    }
}