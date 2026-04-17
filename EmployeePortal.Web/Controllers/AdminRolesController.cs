using EmployeePortal.Data.Models;
using EmployeePortal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminRolesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminRolesController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
            var rows = new List<AdminUserRoleRowViewModel>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                rows.Add(new AdminUserRoleRowViewModel
                {
                    UserId = u.Id,
                    Email = u.Email ?? string.Empty,
                    FullName = $"{u.FirstName} {u.LastName}".Trim(),
                    IsHr = roles.Contains("HR")
                });
            }

            return View(rows);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetHr(string userId, bool setHr)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                TempData["ErrorMessage"] = "Invalid user.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            var inHr = await _userManager.IsInRoleAsync(user, "HR");
            if (setHr && !inHr)
            {
                var result = await _userManager.AddToRoleAsync(user, "HR");
                if (!result.Succeeded)
                {
                    TempData["ErrorMessage"] = string.Join(" ", result.Errors.Select(e => e.Description));
                    return RedirectToAction(nameof(Index));
                }
            }
            else if (!setHr && inHr)
            {
                var result = await _userManager.RemoveFromRoleAsync(user, "HR");
                if (!result.Succeeded)
                {
                    TempData["ErrorMessage"] = string.Join(" ", result.Errors.Select(e => e.Description));
                    return RedirectToAction(nameof(Index));
                }
            }

            TempData["SuccessMessage"] = "HR role updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
