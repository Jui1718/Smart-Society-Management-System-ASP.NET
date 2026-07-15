using Microsoft.EntityFrameworkCore;
using SmartSocietyManagementSystem.Data;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Repositories
{
    public class MaintenanceRepository : IMaintenanceRepository
    {
        private readonly ApplicationDbContext _context;

        public MaintenanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<MaintenancePayment>> GetAllPaymentsAsync()
        {
            return await _context.MaintenancePayments
                .Include(p => p.Resident!).ThenInclude(r => r.Flat)
                .OrderByDescending(p => p.GeneratedDate)
                .ToListAsync();
        }

        public async Task<MaintenancePayment?> GetPaymentByIdAsync(int id)
        {
            return await _context.MaintenancePayments
                .Include(p => p.Resident!).ThenInclude(r => r.Flat)
                .FirstOrDefaultAsync(p => p.PaymentId == id);
        }

        public async Task AddPaymentAsync(MaintenancePayment payment)
        {
            _context.MaintenancePayments.Add(payment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePaymentAsync(MaintenancePayment payment)
        {
            _context.MaintenancePayments.Update(payment);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePaymentAsync(int id)
        {
            var payment = await _context.MaintenancePayments.FirstOrDefaultAsync(p => p.PaymentId == id);
            if (payment != null)
            {
                _context.MaintenancePayments.Remove(payment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<decimal> GetTotalCollectedThisMonthAsync()
        {
            var now = DateTime.Now;
            return await _context.MaintenancePayments
                .Where(p => p.Status == "Paid" && p.PaymentDate != null &&
                            p.PaymentDate.Value.Month == now.Month &&
                            p.PaymentDate.Value.Year == now.Year)
                .SumAsync(p => p.Amount);
        }

        public async Task<List<MaintenancePayment>> GetPaymentsByResidentIdAsync(int residentId)
        {
            return await _context.MaintenancePayments
            .Where(p => p.ResidentId == residentId)
            .OrderByDescending(p => p.GeneratedDate)
            .ToListAsync();
        }
    }
}