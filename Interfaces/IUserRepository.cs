using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(int id);
        Task UpdateUserAsync(User user);
        Task<User?> GetUserByResetTokenAsync(string token);
        Task AddUserAsync(User user);
    }
}