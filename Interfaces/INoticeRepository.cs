using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Interfaces
{
    public interface INoticeRepository
    {
        Task<List<Notice>> GetAllNoticesAsync();
        Task<Notice?> GetNoticeByIdAsync(int id);
        Task AddNoticeAsync(Notice notice);
        Task UpdateNoticeAsync(Notice notice);
        Task DeleteNoticeAsync(int id);
        Task<List<Notice>> GetRecentNoticesAsync(int count);
    }
}