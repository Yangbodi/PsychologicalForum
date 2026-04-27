using PsychologicalForumManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Mood
{
    public class CreateMoodRecordRequest
    {
        /// <summary>
        /// 心情类型
        /// </summary>
        public MoodType MoodType { get; set; }

        /// <summary>
        /// 心情描述
        /// </summary>
        [Required]
        [StringLength(500)]
        public string Description { get; set; }
    }
}
