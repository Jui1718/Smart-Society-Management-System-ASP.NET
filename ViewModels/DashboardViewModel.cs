using SmartSocietyManagementSystem.Models;
namespace SmartSocietyManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalResidents { get; set; }
        public int TotalFlats { get; set; }
        public int TotalVisitors { get; set; }
        public int PendingComplaints { get; set; }
        public decimal MonthlyMaintenanceCollected { get; set; }
        public List<Notice>? RecentNotices { get; set; }
    }
}