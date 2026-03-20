using EmployeePortal.Data.Models;
using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels.DashboardViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeePortal.Web.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILeaveRequestService _leaveRequestService;
        private readonly ILeaveSummaryService _leaveSummaryService;

        public DashboardController(
            UserManager<ApplicationUser> userManager,
            ILeaveRequestService leaveRequestService,
            ILeaveSummaryService leaveSummaryService)
        {
            _userManager = userManager;
            _leaveRequestService = leaveRequestService;
            _leaveSummaryService = leaveSummaryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("HR") || User.IsInRole("Admin"))
            {
                var pending = await _leaveRequestService.GetAllPendingRequestsAsync();

                var onLeaveToday = await _leaveRequestService
                    .GetCurrentlyOnLeaveAsync(DateTime.Today);

                var vm = new HrDashboardViewModel
                {
                    PendingCount = pending.Count(),
                    LatestPending = pending.Take(10).ToList(),
                    OnLeaveTodayCount = onLeaveToday.Count()
                };

                return View("Hr", vm);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var year = DateTime.UtcNow.Year;
            await _leaveSummaryService.EnsureSummariesForUserAndYearAsync(userId, year);

            var summaries = await _leaveSummaryService.GetSummariesForUserAsync(userId);

            var paidLeave = summaries
                .FirstOrDefault(s => s.Year == year && s.LeaveType.CountsTowardAnnualLeave);

            var employeeVm = new EmployeeDashboardViewModel
            {
                RemainingAnnualLeaveDays = paidLeave != null ? (paidLeave.TotalDays - paidLeave.UsedDays) : 0
            };

            return View("Employee", employeeVm);
        }
    }
}