using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Interfaces
{
    public interface IMaintenanceRepository
    {
        Task<List<MaintenancePayment>> GetAllPaymentsAsync();
        Task<MaintenancePayment?> GetPaymentByIdAsync(int id);
        Task AddPaymentAsync(MaintenancePayment payment);
        Task UpdatePaymentAsync(MaintenancePayment payment);
        Task DeletePaymentAsync(int id);
        Task<decimal> GetTotalCollectedThisMonthAsync();
        Task<List<MaintenancePayment>> GetPaymentsByResidentIdAsync(int residentId);
    }
}