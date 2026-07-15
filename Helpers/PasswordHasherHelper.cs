using Microsoft.AspNetCore.Identity;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Helpers
{
    public static class PasswordHasherHelper
    {
        public static string HashPassword(string plainPassword)
        {
            var hasher = new PasswordHasher<User>();
            return hasher.HashPassword(null!, plainPassword);
        }

        public static bool VerifyPassword(string hashedPassword, string plainPassword)
        {
            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(null!, hashedPassword, plainPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}