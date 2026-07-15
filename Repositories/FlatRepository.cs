using Microsoft.EntityFrameworkCore;
using SmartSocietyManagementSystem.Data;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Repositories
{
    public class FlatRepository : IFlatRepository
    {
        private readonly ApplicationDbContext _context;

        public FlatRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Flat>> GetAllFlatsAsync()
        {
            return await _context.Flats.ToListAsync();
        }

        public async Task<Flat?> GetFlatByIdAsync(int id)
        {
            return await _context.Flats.FirstOrDefaultAsync(f => f.FlatId == id);
        }

        public async Task AddFlatAsync(Flat flat)
        {
            _context.Flats.Add(flat);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateFlatAsync(Flat flat)
        {
            _context.Flats.Update(flat);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteFlatAsync(int id)
        {
            var flat = await _context.Flats.FirstOrDefaultAsync(f => f.FlatId == id);
            if (flat != null)
            {
                _context.Flats.Remove(flat);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetTotalFlatsAsync()
        {
            return await _context.Flats.CountAsync();
        }
    }
}