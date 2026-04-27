using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PsychologicalForumManager.Application.Dtos.Mood;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Infrastructure.Interfaces;
using PsychologicalForumManager.Infrastructure.Services;

namespace PsychologicalForumManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [EnableCors]
    public class MoodController : ControllerBase
    {
        private readonly IMoodService _moodService;

        public MoodController(IMoodService moodService)
        {
            _moodService = moodService;
        }

        /// <summary>
        /// 记录今日心情
        /// </summary>
        [HttpPost]
        public async Task<ApiResponse<MoodRecordDto>> RecordMood([FromBody] CreateMoodRecordRequest request)
        {
            var record = await _moodService.RecordMoodAsync(request);
            return ApiResponse<MoodRecordDto>.Success(record);
        }

        /// <summary>
        /// 获取心情统计图表数据
        /// </summary>
        [HttpGet("chart")]
        public async Task<ApiResponse<MoodChartDataDto>> GetMoodChart([FromQuery] int days = 7)
        {
            var data = await _moodService.GetMoodChartDataAsync(days);
            return ApiResponse<MoodChartDataDto>.Success(data);
        }

        /// <summary>
        /// 获取心情记录历史
        /// </summary>
        [HttpGet("history")]
        public async Task<ApiResponse<PagedList<MoodRecordDto>>> GetMoodHistory(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            var history = await _moodService.GetMoodHistoryAsync(pageIndex, pageSize);
            return ApiResponse<PagedList<MoodRecordDto>>.Success(history);
        }

        /// <summary>
        /// 修改今日心情记录
        /// </summary>
        [HttpPut("today")]
        public async Task<ApiResponse<MoodRecordDto>> UpdateTodayMood([FromBody] CreateMoodRecordRequest request)
        {
            var record = await _moodService.UpdateTodayMoodAsync(request);
            return ApiResponse<MoodRecordDto>.Success(record, "修改成功");
        }
    }
}
