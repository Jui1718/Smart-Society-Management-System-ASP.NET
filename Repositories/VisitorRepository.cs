using Microsoft.EntityFrameworkCore;
using SmartSocietyManagementSystem.Data;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Repositories
{
    public class VisitorRepository : IVisitorRepository
    {
        private readonly ApplicationDbContext _context;

        public VisitorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Visitor>> GetAllVisitorsAsync()
        {
            return await _context.Visitors
                .Include(v => v.Flat)
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();
        }

        public async Task<Visitor?> GetVisitorByIdAsync(int id)
        {
            return await _context.Visitors
                .Include(v => v.Flat)
                .FirstOrDefaultAsync(v => v.VisitorId == id);
        }

        public async Task AddVisitorAsync(Visitor visitor)
        {
            _context.Visitors.Add(visitor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateVisitorAsync(Visitor visitor)
        {
            _context.Visitors.Update(visitor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteVisitorAsync(int id)
        {
            var visitor = await _context.Visitors.FirstOrDefaultAsync(v => v.VisitorId == id);
            if (visitor != null)
            {
                _context.Visitors.Remove(visitor);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetTotalPendingVisitorsAsync()
        {
            return await _context.Visitors.CountAsync(v => v.Status == "Pending");
        }

        public async Task<int> GetTotalVisitorsAsync()
        {
            return await _context.Visitors.CountAsync();
        }
    }
}