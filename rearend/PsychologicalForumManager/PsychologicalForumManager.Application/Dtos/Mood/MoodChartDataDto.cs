using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Mood
{
    public class MoodChartDataDto
    {
        /// <summary>
        /// 日期列表
        /// </summary>
        public List<string> Dates { get; set; }

        /// <summary>
        /// 心情值列表
        /// </summary>
        public List<int> MoodValues { get; set; }

    }
}
