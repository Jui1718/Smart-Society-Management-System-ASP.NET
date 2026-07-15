using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Interfaces;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession]
    public class ResidentDashboardController : Controller
    {
        private readonly IResidentRepository _residentRepository;
        private readonly IComplaintRepository _complaintRepository;
        private readonly INoticeRepository _noticeRepository;
        private readonly IMaintenanceRepository _maintenanceRepository;

        public ResidentDashboardController(
            IResidentRepository residentRepository,
            IComplaintRepository complaintRepository,
            INoticeRepository noticeRepository,
            IMaintenanceRepository maintenanceRepository)
        {
            _residentRepository = residentRepository;
            _complaintRepository = complaintRepository;
            _noticeRepository = noticeRepository;
            _maintenanceRepository = maintenanceRepository;
        }

        public async Task<IActionResult> Index()
        {
            int userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var resident = await _residentRepository.GetResidentByUserIdAsync(userId);

            if (resident == null)
            {
                return Content("Your account is not linked to a resident profile. Please contact the Admin.");
            }

            ViewBag.Resident = resident;
            ViewBag.RecentNotices = await _noticeRepository.GetRecentNoticesAsync(3);
            ViewBag.MyPayments = await _maintenanceRepository.GetPaymentsByResidentIdAsync(resident.ResidentId);

            return View();
        }
    }
}