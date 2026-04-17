using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeePortal.Web.Controllers
{
    public class HRLeaveRequestController : Controller
    {
        private readonly ILeaveRequestService _leaveRequestService;
        private readonly ILeaveSummaryService _leaveSummaryService;

        public HRLeaveRequestController(ILeaveRequestService leaveRequestService, 
            ILeaveSummaryService leaveSummaryService)
        {
            this._leaveRequestService = leaveRequestService;
            this._leaveSummaryService = leaveSummaryService;

        }
        [Authorize(Roles = "HR, Admin")]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Pending));
        }

        [Authorize(Roles = "HR, Admin")]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var vm = await _leaveRequestService.GetByIdAsync(id);
            return View(vm);
        }

        [Authorize(Roles = "HR, Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(LeaveRequestDecisionViewModel model)
        {
            var hrId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (hrId == null) return Unauthorized();

            await _leaveRequestService.ApproveAsync(model.Id, hrId, model.HrComment);
            return RedirectToAction(nameof(Pending));
        }

        [Authorize(Roles = "HR, Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(LeaveRequestDecisionViewModel model)
        {
            var hrId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (hrId == null) return Unauthorized();

            await _leaveRequestService.RejectAsync(model.Id, hrId, model.HrComment);
            return RedirectToAction(nameof(Pending));
        }

        [Authorize(Roles = "HR, Admin")]
        [HttpGet]
        public async Task<IActionResult> OnLeave(DateTime? date)
        {
            var targetDate = date ?? DateTime.Today;
            ViewBag.Date = targetDate;

            var list = await _leaveRequestService.GetCurrentlyOnLeaveAsync(targetDate);
            return View(list);
        }

        [Authorize(Roles = "HR, Admin")]
        [HttpGet]
        public async Task<IActionResult> Pending([FromQuery] LeaveRequestPendingFilterViewModel filter)
        {
            ViewBag.Filter = filter;
            var pending = await _leaveRequestService.GetPendingForHrAsync(filter);
            return View(pending);
        }
    }
}
