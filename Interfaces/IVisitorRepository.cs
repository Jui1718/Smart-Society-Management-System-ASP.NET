using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Interfaces
{
    public interface IVisitorRepository
    {
        Task<List<Visitor>> GetAllVisitorsAsync();
        Task<Visitor?> GetVisitorByIdAsync(int id);
        Task AddVisitorAsync(Visitor visitor);
        Task UpdateVisitorAsync(Visitor visitor);
        Task DeleteVisitorAsync(int id);
        Task<int> GetTotalPendingVisitorsAsync();
        Task<int> GetTotalVisitorsAsync();
    }
}