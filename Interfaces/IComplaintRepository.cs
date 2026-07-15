using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Interfaces
{
    public interface IComplaintRepository
    {
        Task<List<Complaint>> GetAllComplaintsAsync();
        Task<Complaint?> GetComplaintByIdAsync(int id);
        Task AddComplaintAsync(Complaint complaint);
        Task UpdateComplaintAsync(Complaint complaint);
        Task DeleteComplaintAsync(int id);
        Task<int> GetPendingComplaintsCountAsync();
    }
}