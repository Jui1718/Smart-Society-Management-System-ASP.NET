using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Helpers;
using SmartSocietyManagementSystem.Interfaces;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession("Admin")]    
    public class ReportController : Controller
    {
        private readonly IResidentRepository _residentRepository;
        private readonly IVisitorRepository _visitorRepository;
        private readonly IComplaintRepository _complaintRepository;
        private readonly IMaintenanceRepository _maintenanceRepository;

        public ReportController(
            IResidentRepository residentRepository,
            IVisitorRepository visitorRepository,
            IComplaintRepository complaintRepository,
            IMaintenanceRepository maintenanceRepository)
        {
            _residentRepository = residentRepository;
            _visitorRepository = visitorRepository;
            _complaintRepository = complaintRepository;
            _maintenanceRepository = maintenanceRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ExportResidentPdf()
        {
            var residents = await _residentRepository.GetAllResidentsAsync();
            byte[] pdfBytes = ResidentReportPdfHelper.Generate(residents);
            return File(pdfBytes, "application/pdf", "ResidentReport.pdf");
        }

        public async Task<IActionResult> ExportResidentExcel()
        {
            var residents = await _residentRepository.GetAllResidentsAsync();
            byte[] excelBytes = ResidentReportExcelHelper.Generate(residents);
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ResidentReport.xlsx");
        }

        public async Task<IActionResult> ExportVisitorPdf()
        {
            var visitors = await _visitorRepository.GetAllVisitorsAsync();
            byte[] pdfBytes = VisitorReportPdfHelper.Generate(visitors);
            return File(pdfBytes, "application/pdf", "VisitorReport.pdf");
        }

        public async Task<IActionResult> ExportVisitorExcel()
        {
            var visitors = await _visitorRepository.GetAllVisitorsAsync();
            byte[] excelBytes = VisitorReportExcelHelper.Generate(visitors);
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "VisitorReport.xlsx");
        }

        public async Task<IActionResult> ExportComplaintPdf()
        {
            var complaints = await _complaintRepository.GetAllComplaintsAsync();
            byte[] pdfBytes = ComplaintReportPdfHelper.Generate(complaints);
            return File(pdfBytes, "application/pdf", "ComplaintReport.pdf");
        }

        public async Task<IActionResult> ExportComplaintExcel()
        {
            var complaints = await _complaintRepository.GetAllComplaintsAsync();
            byte[] excelBytes = ComplaintReportExcelHelper.Generate(complaints);
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ComplaintReport.xlsx");
        }

        public async Task<IActionResult> ExportMaintenancePdf()
        {
            var payments = await _maintenanceRepository.GetAllPaymentsAsync();
            byte[] pdfBytes = MaintenanceReportPdfHelper.Generate(payments);
            return File(pdfBytes, "application/pdf", "MaintenanceReport.pdf");
        }

        public async Task<IActionResult> ExportMaintenanceExcel()
        {
            var payments = await _maintenanceRepository.GetAllPaymentsAsync();
            byte[] excelBytes = MaintenanceReportExcelHelper.Generate(payments);
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MaintenanceReport.xlsx");
        }
    }
}