using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Interfaces
{
    public interface IFlatRepository
    {
        Task<List<Flat>> GetAllFlatsAsync();
        Task<Flat?> GetFlatByIdAsync(int id);
        Task AddFlatAsync(Flat flat);
        Task UpdateFlatAsync(Flat flat);
        Task DeleteFlatAsync(int id);
        Task<int> GetTotalFlatsAsync();
    }
}