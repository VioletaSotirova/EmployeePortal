using EmployeePortal.Data;
using EmployeePortal.Data.Models;
using EmployeePortal.Services.Data;
using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmployeePortal.Web.Controllers
{
    [Authorize]
    public class LeaveRequestController : Controller
    {
        private readonly ILeaveRequestService _leaveRequestService;

        public LeaveRequestController(ILeaveRequestService leaveRequestService)
        {
            _leaveRequestService = leaveRequestService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string userId)
        {
            var idUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var leaveRequestsList = await _leaveRequestService.GetAllRequestsAsync(idUser);

            return View(leaveRequestsList);
        }

        [HttpGet]

        public async Task<IActionResult> Create()
        {
            var model = await _leaveRequestService.GetCreateLeaveRequestAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(LeaveRequestCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var refreshedModel = await _leaveRequestService.GetCreateLeaveRequestAsync();

                model.LeaveTypes = refreshedModel.LeaveTypes;

                return View(model);
            }

            try
            {
                var employeeId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                await _leaveRequestService.CreateLeaveRequestAsync(model, employeeId);

                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                var refreshedModel = await _leaveRequestService.GetCreateLeaveRequestAsync();
                model.LeaveTypes = refreshedModel.LeaveTypes;

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _leaveRequestService.DeleteLeaveRequestAsync(id);
                TempData["SuccessMessage"] = "Leave request deleted successfully.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); 

            if (userId == null)
            {
                return Unauthorized();
            }

            await _leaveRequestService.CancelAsync(id, userId);

            return RedirectToAction(nameof(Index));
        }
    }
}
