using SmartSocietyManagementSystem.Helpers;
using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;
using SmartSocietyManagementSystem.ViewModels;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession("Admin")]    
    public class MaintenanceController : Controller
    {
        private readonly IMaintenanceRepository _maintenanceRepository;
        private readonly IResidentRepository _residentRepository;

        public MaintenanceController(IMaintenanceRepository maintenanceRepository, IResidentRepository residentRepository)
        {
            _maintenanceRepository = maintenanceRepository;
            _residentRepository = residentRepository;
        }

        public async Task<IActionResult> Index()
        {
            var payments = await _maintenanceRepository.GetAllPaymentsAsync();
            return View(payments);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var model = new MaintenanceViewModel
            {
                AvailableResidents = await _residentRepository.GetAllResidentsAsync()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Add(MaintenanceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableResidents = await _residentRepository.GetAllResidentsAsync();
                return View(model);
            }

            var payment = new MaintenancePayment
            {
                ResidentId = model.ResidentId,
                BillingMonth = model.BillingMonth,
                Amount = model.Amount,
                DueDate = model.DueDate,
                Status = "Pending",
                GeneratedDate = DateTime.Now
            };

            await _maintenanceRepository.AddPaymentAsync(payment);
            TempData["SuccessMessage"] = "Maintenance bill generated successfully!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            var payment = await _maintenanceRepository.GetPaymentByIdAsync(id);
            if (payment == null)
            {
                return NotFound();
            }

            payment.Status = "Paid";
            payment.PaymentDate = DateTime.Now;
            await _maintenanceRepository.UpdatePaymentAsync(payment);

            TempData["SuccessMessage"] = "Payment marked as paid!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _maintenanceRepository.GetPaymentByIdAsync(id);
            if (payment == null)
            {
                return NotFound();
            }
            return View(payment);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _maintenanceRepository.DeletePaymentAsync(id);
            TempData["SuccessMessage"] = "Payment record deleted.";
            return RedirectToAction("Index");
        }

        [HttpGet]
public async Task<IActionResult> DownloadReceipt(int id)
{
    var payment = await _maintenanceRepository.GetPaymentByIdAsync(id);

    if (payment == null || payment.Status != "Paid")
    {
        return NotFound();
    }

    byte[] pdfBytes = ReceiptPdfHelper.GenerateReceipt(payment);

    string fileName = $"Receipt_{payment.Resident?.FullName}_{payment.BillingMonth}.pdf";

    return File(pdfBytes, "application/pdf", fileName);
}
    }
}