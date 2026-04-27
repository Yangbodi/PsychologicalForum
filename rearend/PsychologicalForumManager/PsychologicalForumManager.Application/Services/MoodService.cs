using Microsoft.EntityFrameworkCore;
using PsychologicalForumManager.Application.Dtos.Mood;
using PsychologicalForumManager.Application.Interfaces;
using PsychologicalForumManager.Application.Models;
using PsychologicalForumManager.Domain.Entities;
using PsychologicalForumManager.Domain.Exceptions;
using PsychologicalForumManager.Infrastructure.Data;
using PsychologicalForumManager.Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Services
{
    public class MoodService : IMoodService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public MoodService(ApplicationDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        /// <summary>
        /// 记录今日心情
        /// </summary>
        public async Task<MoodRecordDto> RecordMoodAsync(CreateMoodRecordRequest request)
        {
            var userId = _currentUserService.UserId;
            var today = DateTime.Today;

            // 检查今天是否已记录
            var existingRecord = await _context.MoodRecords
                .FirstOrDefaultAsync(m => m.UserId == userId && m.RecordDate.Date == today);

            if (existingRecord != null)
                throw new BusinessException("今天已经记录过心情了");

            var record = new MoodRecord
            {
                MoodType = request.MoodType,
                Description = request.Description.Trim(),
                UserId = (Guid)userId,
                RecordDate = today
            };

            _context.MoodRecords.Add(record);
            await _context.SaveChangesAsync();

            return MapToDto(record);
        }

        /// <summary>
        /// 获取心情统计图表数据
        /// </summary>
        public async Task<MoodChartDataDto> GetMoodChartDataAsync(int days)
        {
            var userId = _currentUserService.UserId;
            if (days != 7 && days != 30)
                throw new BusinessException("统计天数只能是7天或30天");

            var endDate = DateTime.Today;
            var startDate = endDate.AddDays(-(days - 1));

            var records = await _context.MoodRecords
                .Where(m => m.UserId == userId && m.RecordDate >= startDate && m.RecordDate <= endDate)
                .OrderBy(m => m.RecordDate)
                .ToListAsync();

            var dates = new List<string>();
            var moodValues = new List<int>();

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                dates.Add(date.ToString("MM-dd"));
                var record = records.FirstOrDefault(r => r.RecordDate.Date == date.Date);
                moodValues.Add(record?.MoodType != null ? (int)record.MoodType : 0);
            }

            return new MoodChartDataDto
            {
                Dates = dates,
                MoodValues = moodValues
            };
        }
        /// <summary>
        /// 修改今日心情记录
        /// </summary>
        public async Task<MoodRecordDto> UpdateTodayMoodAsync(CreateMoodRecordRequest request)
        {
            var today = DateTime.Today;
            var userId = _currentUserService.UserId;
            // 获取今天的记录
            var record = await _context.MoodRecords
                .FirstOrDefaultAsync(m => m.UserId == userId && m.RecordDate.Date == today);

            if (record == null)
                throw new BusinessException("今天还没有记录心情");

            // 更新记录
            record.MoodType = request.MoodType;
            record.Description = request.Description.Trim();
            await _context.SaveChangesAsync();

            return MapToDto(record);
        }
        /// <summary>
        /// 获取心情记录历史
        /// </summary>
        public async Task<PagedList<MoodRecordDto>> GetMoodHistoryAsync(int pageIndex = 1, int pageSize = 10)
        {

            var userId = _currentUserService.UserId;
            var query = _context.MoodRecords
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.RecordDate);

            var totalCount = await query.CountAsync();

            var records = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = records.Select(MapToDto).ToList();

            return new PagedList<MoodRecordDto>(dtos, totalCount, pageIndex, pageSize);
        }

        private MoodRecordDto MapToDto(MoodRecord record)
        {
            return new MoodRecordDto
            {
                Id = record.Id,
                MoodType = record.MoodType,
                MoodTypeName = record.MoodType.ToString(),
                Description = record.Description,
                RecordDate = record.RecordDate
            };
        }
    }
}
