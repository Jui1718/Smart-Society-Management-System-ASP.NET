using Microsoft.EntityFrameworkCore;
using SmartSocietyManagementSystem.Data;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Repositories
{
    public class ResidentRepository : IResidentRepository
    {
        private readonly ApplicationDbContext _context;

        public ResidentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Resident>> GetAllResidentsAsync()
        {
            return await _context.Residents
                .Include(r => r.Flat)
                .ToListAsync();
        }

        public async Task<Resident?> GetResidentByIdAsync(int id)
        {
            return await _context.Residents
                .Include(r => r.Flat)
                .FirstOrDefaultAsync(r => r.ResidentId == id);
        }

        public async Task AddResidentAsync(Resident resident)
        {
            _context.Residents.Add(resident);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateResidentAsync(Resident resident)
        {
            _context.Residents.Update(resident);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteResidentAsync(int id)
        {
            var resident = await _context.Residents.FirstOrDefaultAsync(r => r.ResidentId == id);
            if (resident != null)
            {
                _context.Residents.Remove(resident);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetTotalResidentsAsync()
        {
            return await _context.Residents.CountAsync();
        }

        public async Task<Resident?> GetResidentByUserIdAsync(int userId)
        {
            return await _context.Residents
            .Include(r => r.Flat)
            .FirstOrDefaultAsync(r => r.UserId == userId);
        }
    }
}