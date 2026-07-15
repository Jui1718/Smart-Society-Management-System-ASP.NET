using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Interfaces
{
    public interface IResidentRepository
    {
        Task<List<Resident>> GetAllResidentsAsync();
        Task<Resident?> GetResidentByIdAsync(int id);
        Task AddResidentAsync(Resident resident);
        Task UpdateResidentAsync(Resident resident);
        Task DeleteResidentAsync(int id);
        Task<int> GetTotalResidentsAsync();
        Task<Resident?> GetResidentByUserIdAsync(int userId);
    }
}