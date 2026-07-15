using Microsoft.EntityFrameworkCore;
using SmartSocietyManagementSystem.Data;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Repositories
{
    public class ComplaintRepository : IComplaintRepository
    {
        private readonly ApplicationDbContext _context;

        public ComplaintRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Complaint>> GetAllComplaintsAsync()
        {
            return await _context.Complaints
                .Include(c => c.Resident)
                .OrderByDescending(c => c.RaisedDate)
                .ToListAsync();
        }

        public async Task<Complaint?> GetComplaintByIdAsync(int id)
        {
            return await _context.Complaints
                .Include(c => c.Resident)
                .FirstOrDefaultAsync(c => c.ComplaintId == id);
        }

        public async Task AddComplaintAsync(Complaint complaint)
        {
            _context.Complaints.Add(complaint);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateComplaintAsync(Complaint complaint)
        {
            _context.Complaints.Update(complaint);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteComplaintAsync(int id)
        {
            var complaint = await _context.Complaints.FirstOrDefaultAsync(c => c.ComplaintId == id);
            if (complaint != null)
            {
                _context.Complaints.Remove(complaint);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetPendingComplaintsCountAsync()
        {
            return await _context.Complaints.CountAsync(c => c.Status == "Pending");
        }
    }
}