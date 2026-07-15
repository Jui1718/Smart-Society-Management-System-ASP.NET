using Microsoft.AspNetCore.Mvc;
using SmartSocietyManagementSystem.Filters;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Models;
using SmartSocietyManagementSystem.ViewModels;

namespace SmartSocietyManagementSystem.Controllers
{
    [AuthorizeSession]
    public class ComplaintController : Controller
    {
        private readonly IComplaintRepository _complaintRepository;
        private readonly IResidentRepository _residentRepository;

        public ComplaintController(IComplaintRepository complaintRepository, IResidentRepository residentRepository)
        {
            _complaintRepository = complaintRepository;
            _residentRepository = residentRepository;
        }

        // GET: /Complaint
        public async Task<IActionResult> Index()
        {
            var complaints = await _complaintRepository.GetAllComplaintsAsync();

            var roleName = HttpContext.Session.GetString("RoleName");
            if (roleName == "Resident")
            {
                int userId = HttpContext.Session.GetInt32("UserId")!.Value;
                complaints = complaints.Where(c => c.Resident != null && c.Resident.UserId == userId).ToList();
            }

            return View(complaints);
        }

        // GET: /Complaint/Add
        [HttpGet]
public async Task<IActionResult> Add()
{
    var roleName = HttpContext.Session.GetString("RoleName");
    var model = new ComplaintViewModel();

    if (roleName == "Resident")
    {
        int userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var resident = await _residentRepository.GetResidentByUserIdAsync(userId);
        if (resident != null)
        {
            model.ResidentId = resident.ResidentId;
        }
    }
    else
    {
        model.AvailableResidents = await _residentRepository.GetAllResidentsAsync();
    }

    return View(model);
}

        // POST: /Complaint/Add
        [HttpPost]
        public async Task<IActionResult> Add(ComplaintViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableResidents = await _residentRepository.GetAllResidentsAsync();
                return View(model);
            }

            var complaint = new Complaint
        {
            Title = model.Title,
            Description = model.Description,
            Category = model.Category,
            ResidentId = model.ResidentId,
            Status = "Pending",
            RaisedDate = DateTime.Now,
            AssignedTo = model.AssignedTo
        };

            await _complaintRepository.AddComplaintAsync(complaint);

            TempData["SuccessMessage"] = "Complaint raised successfully!";
            return RedirectToAction("Index");
        }

        // POST: /Complaint/MarkInProgress/5
        [HttpPost]
        public async Task<IActionResult> MarkInProgress(int id)
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }
            var complaint = await _complaintRepository.GetComplaintByIdAsync(id);
            if (complaint == null)
            {
                return NotFound();
            }

            complaint.Status = "In Progress";
            await _complaintRepository.UpdateComplaintAsync(complaint);

            TempData["SuccessMessage"] = "Complaint marked as In Progress.";
            return RedirectToAction("Index");
        }

        // POST: /Complaint/MarkResolved/5
        [HttpPost]
        public async Task<IActionResult> MarkResolved(int id)
        {
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return Forbid();
            }
            var complaint = await _complaintRepository.GetComplaintByIdAsync(id);
            if (complaint == null)
            {
                return NotFound();
            }

            complaint.Status = "Resolved";
            complaint.ResolvedDate = DateTime.Now;
            await _complaintRepository.UpdateComplaintAsync(complaint);

            TempData["SuccessMessage"] = "Complaint marked as Resolved.";
            return RedirectToAction("Index");
        }

        // GET: /Complaint/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var complaint = await _complaintRepository.GetComplaintByIdAsync(id);
            if (complaint == null)
            {
                return NotFound();
            }
            return View(complaint);
        }

        // POST: /Complaint/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _complaintRepository.DeleteComplaintAsync(id);
            TempData["SuccessMessage"] = "Complaint deleted.";
            return RedirectToAction("Index");
        }

        [HttpGet]
public async Task<IActionResult> Edit(int id)
{
    if (HttpContext.Session.GetString("RoleName") != "Admin")
    {
        return Forbid();
    }

    var complaint = await _complaintRepository.GetComplaintByIdAsync(id);
    if (complaint == null)
    {
        return NotFound();
    }

    var model = new ComplaintViewModel
    {
        ComplaintId = complaint.ComplaintId,
        Title = complaint.Title,
        Description = complaint.Description,
        Category = complaint.Category,
        ResidentId = complaint.ResidentId,
        AssignedTo = complaint.AssignedTo,
        AvailableResidents = await _residentRepository.GetAllResidentsAsync()
    };

    return View(model);
}

[HttpPost]
public async Task<IActionResult> Edit(ComplaintViewModel model)
{
    if (HttpContext.Session.GetString("RoleName") != "Admin")
    {
        return Forbid();
    }

    if (!ModelState.IsValid)
    {
        model.AvailableResidents = await _residentRepository.GetAllResidentsAsync();
        return View(model);
    }

    var complaint = await _complaintRepository.GetComplaintByIdAsync(model.ComplaintId);
    if (complaint == null)
    {
        return NotFound();
    }

    complaint.Title = model.Title;
    complaint.Description = model.Description;
    complaint.Category = model.Category;
    complaint.AssignedTo = model.AssignedTo;

    await _complaintRepository.UpdateComplaintAsync(complaint);
    TempData["SuccessMessage"] = "Complaint updated successfully!";
    return RedirectToAction("Index");
}
    }
}