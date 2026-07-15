using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Interfaces;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession]
    public class SecurityDashboardController : Controller
    {
        private readonly IVisitorRepository _visitorRepository;

        public SecurityDashboardController(IVisitorRepository visitorRepository)
        {
            _visitorRepository = visitorRepository;
        }

        public async Task<IActionResult> Index()
        {
            var visitors = await _visitorRepository.GetAllVisitorsAsync();
            return View(visitors);
        }
    }
}