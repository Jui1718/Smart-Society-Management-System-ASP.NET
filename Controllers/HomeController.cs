using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.ViewModels;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession]
    public class HomeController : Controller
    {
        private readonly IResidentRepository _residentRepository;
        private readonly IFlatRepository _flatRepository;
        private readonly IVisitorRepository _visitorRepository;
        private readonly IComplaintRepository _complaintRepository;
        private readonly IMaintenanceRepository _maintenanceRepository;
        private readonly INoticeRepository _noticeRepository;

        public HomeController(
            IResidentRepository residentRepository,
            IFlatRepository flatRepository,
            IVisitorRepository visitorRepository,
            IComplaintRepository complaintRepository,
            IMaintenanceRepository maintenanceRepository,
            INoticeRepository noticeRepository)
        {
            _residentRepository = residentRepository;
            _flatRepository = flatRepository;
            _visitorRepository = visitorRepository;
            _complaintRepository = complaintRepository;
            _maintenanceRepository = maintenanceRepository;
            _noticeRepository = noticeRepository;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                TotalResidents = await _residentRepository.GetTotalResidentsAsync(),
                TotalFlats = await _flatRepository.GetTotalFlatsAsync(),
                TotalVisitors = await _visitorRepository.GetTotalVisitorsAsync(),
                PendingComplaints = await _complaintRepository.GetPendingComplaintsCountAsync(),
                MonthlyMaintenanceCollected = await _maintenanceRepository.GetTotalCollectedThisMonthAsync(),
                RecentNotices = await _noticeRepository.GetRecentNoticesAsync(3)
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}