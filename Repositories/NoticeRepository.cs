using Microsoft.EntityFrameworkCore;
using SmartSocietyManagementSystem.Data;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Repositories
{
    public class NoticeRepository : INoticeRepository
    {
        private readonly ApplicationDbContext _context;

        public NoticeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Notice>> GetAllNoticesAsync()
        {
            return await _context.Notices
                .OrderByDescending(n => n.PostedDate)
                .ToListAsync();
        }

        public async Task<Notice?> GetNoticeByIdAsync(int id)
        {
            return await _context.Notices.FirstOrDefaultAsync(n => n.NoticeId == id);
        }

        public async Task AddNoticeAsync(Notice notice)
        {
            _context.Notices.Add(notice);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateNoticeAsync(Notice notice)
        {
            _context.Notices.Update(notice);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteNoticeAsync(int id)
        {
            var notice = await _context.Notices.FirstOrDefaultAsync(n => n.NoticeId == id);
            if (notice != null)
            {
                _context.Notices.Remove(notice);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Notice>> GetRecentNoticesAsync(int count)
        {
            return await _context.Notices
            .OrderByDescending(n => n.PostedDate)
            .Take(count)
            .ToListAsync();
        }
    }
}