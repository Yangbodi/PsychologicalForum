using System.ComponentModel.DataAnnotations;
using PsychologicalForumManager.Domain.Enums;

namespace PsychologicalForumManager.Domain.Entities
{
    public class MoodRecord : BaseEntity
    {
        /// <summary>
        /// 心情类型
        /// </summary>
        [Required]
        public MoodType MoodType { get; set; }


        /// <summary>
        /// 心情描述
        /// </summary>
        [StringLength(500)]
        public string Description { get; set; }


        /// <summary>
        /// 记录日期
        /// </summary>
        [Required]
        public DateTime RecordDate { get; set; }


        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

    }
}