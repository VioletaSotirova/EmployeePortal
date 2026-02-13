using EmployeePortal.Data;
using EmployeePortal.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Web.Controllers
{
    [Authorize]
    public class LeaveRequestController : Controller
    {

        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public LeaveRequestController(ApplicationDbContext dbContext, UserManager<ApplicationUser> userManager)
        {

            this.dbContext = dbContext;
            this.userManager = userManager;

        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await userManager.GetUserAsync(User);

            var leaveRequests = await dbContext.LeaveRequests
                .Where(lr => lr.EmployeeId == user.Id)
                .OrderByDescending(lr => lr.CreatedOn)
                .ToListAsync();

            return View(leaveRequests);
        }

        [HttpGet]

        public async Task<IActionResult> Create()
        {
            var leaveTypes = await dbContext.LeaveTypes.ToListAsync();
            ViewBag.LeaveTypes = leaveTypes;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(LeaveRequest leaveRequest)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.GetUserAsync(User);

                if (user != null)
                {

                }

                leaveRequest.EmployeeId = user.Id;
                leaveRequest.CreatedOn = DateTime.UtcNow;

                dbContext.LeaveRequests.Add(leaveRequest);
                await dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var leaveTypes = await dbContext.LeaveTypes.ToListAsync();
            ViewBag.LeaveTypes = leaveTypes;
            return View(leaveRequest);
        }
    }
}
