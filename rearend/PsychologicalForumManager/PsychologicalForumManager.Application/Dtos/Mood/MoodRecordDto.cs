using PsychologicalForumManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Mood
{
    public class MoodRecordDto
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 心情类型
        /// </summary>
        public MoodType MoodType { get; set; }

        /// <summary>
        /// 心情类型名称
        /// </summary>
        public string MoodTypeName { get; set; }

        /// <summary>
        /// 心情描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 记录日期
        /// </summary>
        public DateTime RecordDate { get; set; }
    }
}
