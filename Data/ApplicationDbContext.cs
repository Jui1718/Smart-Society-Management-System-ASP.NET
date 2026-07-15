using Microsoft.EntityFrameworkCore;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Flat> Flats { get; set; }
        public DbSet<Resident> Residents { get; set; }
        public DbSet<Visitor> Visitors { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<Notice> Notices { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<MaintenancePayment> MaintenancePayments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Resident" },
                new Role { RoleId = 3, RoleName = "Security" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FullName = "System Administrator",
                    Email = "admin@smartsociety.com",
                    PasswordHash = "AQAAAAIAAYagAAAAEHp53FywpgEQ6vRex5m4Qt6xq7ti6eh/WI+xT4SqGxEzsGyL1Hb81CVlOENwJG+8rA==",
                    RoleId = 1
                }
            );
        }
    }
}