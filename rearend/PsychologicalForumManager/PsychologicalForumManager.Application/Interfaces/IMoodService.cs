using PsychologicalForumManager.Application.Dtos.Mood;
using PsychologicalForumManager.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Interfaces
{
    public interface IMoodService
    {
        /// <summary>
        /// 记录今日心情
        /// </summary>
        Task<MoodRecordDto> RecordMoodAsync(CreateMoodRecordRequest request);

        /// <summary>
        /// 获取心情统计图表数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="days">统计天数(7或30)</param>
        Task<MoodChartDataDto> GetMoodChartDataAsync(int days);

        /// <summary>
        /// 修改今日心情记录
        /// </summary>
        Task<MoodRecordDto> UpdateTodayMoodAsync(CreateMoodRecordRequest request);

        /// <summary>
        /// 获取心情记录历史
        /// </summary>
        Task<PagedList<MoodRecordDto>> GetMoodHistoryAsync(int pageIndex = 1, int pageSize = 10);
    }
}
