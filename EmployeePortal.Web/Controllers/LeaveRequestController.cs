using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeePortal.Web.Controllers
{
    [Authorize]
    public class LeaveRequestController : Controller
    {
        private readonly ILeaveRequestService _leaveRequestService;
        private readonly ILeaveSummaryService _leaveSummaryService;

        public LeaveRequestController(
            ILeaveRequestService leaveRequestService,
            ILeaveSummaryService leaveSummaryService)
        {
            _leaveRequestService = leaveRequestService;
            _leaveSummaryService = leaveSummaryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string userId)
        {
            var idUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(idUser))
                return Unauthorized();

            var currentYear = DateTime.UtcNow.Year;
            await _leaveSummaryService.EnsureSummariesForUserAndYearAsync(idUser, currentYear);
            await _leaveSummaryService.EnsureSummariesForUserAndYearAsync(idUser, currentYear - 1);

            var leaveRequestsList = await _leaveRequestService.GetAllRequestsAsync(idUser);

            return View(leaveRequestsList);
        }

        [HttpGet]
        public async Task<IActionResult> Summary()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var currentYear = DateTime.UtcNow.Year;
            var previousYear = currentYear - 1;

            await _leaveSummaryService.EnsureSummariesForUserAndYearAsync(userId, currentYear);
            await _leaveSummaryService.EnsureSummariesForUserAndYearAsync(userId, previousYear);

            var allSummaries = await _leaveSummaryService.GetSummariesForUserAsync(userId);

            var currentYearModels = allSummaries
                .Where(s => s.Year == currentYear)
                .Select(s => new LeaveSummaryItemViewModel
                {
                    LeaveTypeName = s.LeaveType.Name,
                    Year = s.Year,
                    TotalDays = s.TotalDays,
                    UsedDays = s.UsedDays
                })
                .OrderBy(x => x.LeaveTypeName)
                .ToList();

            var previousYearModels = allSummaries
                .Where(s => s.Year == previousYear)
                .Select(s => new LeaveSummaryItemViewModel
                {
                    LeaveTypeName = s.LeaveType.Name,
                    Year = s.Year,
                    TotalDays = s.TotalDays,
                    UsedDays = s.UsedDays
                })
                .OrderBy(x => x.LeaveTypeName)
                .ToList();

            var vm = new LeaveSummaryPageViewModel
            {
                CurrentYear = currentYear,
                PreviousYear = previousYear,
                CurrentYearSummaries = currentYearModels,
                PreviousYearSummaries = previousYearModels
            };

            return View(vm);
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
