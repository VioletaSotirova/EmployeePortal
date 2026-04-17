using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels.NotificationViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeePortal.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmployeePortal.Web.Controllers
{
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationController(
            INotificationService notificationService,
            UserManager<ApplicationUser> userManager)
        {
            _notificationService = notificationService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10, bool? unreadOnly = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var model = await _notificationService.GetInboxPageAsync(userId, page, pageSize, unreadOnly);

            ViewBag.UnreadOnly = unreadOnly;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id, int page = 1, int pageSize = 10, bool? unreadOnly = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            await _notificationService.MarkAsReadAsync(id, userId);

            return RedirectToAction(nameof(Index), new { page, pageSize, unreadOnly });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, int page = 1, int pageSize = 10, bool? unreadOnly = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var notification = await _notificationService.GetByIdForUserAsync(id, userId, markAsReadIfUnread: true);
            if (notification == null)
            {
                return NotFound();
            }

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.UnreadOnly = unreadOnly;
            return View(notification);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead(int page = 1, int pageSize = 10)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            await _notificationService.MarkAllAsReadAsync(userId);

            return RedirectToAction(nameof(Index), new { page, pageSize });
        }

        [HttpGet]
        public async Task<IActionResult> Compose()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var model = new NotificationComposeViewModel
            {
                Recipients = await GetRecipientOptionsAsync(userId)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Compose(NotificationComposeViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            model.Recipients = await GetRecipientOptionsAsync(userId);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _notificationService.CreateAsync(
                model.RecipientId,
                model.Title,
                model.Message,
                NotificationType.PersonalMessage,
                userId);

            TempData["SuccessMessage"] = "Message sent.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<NotificationRecipientOptionViewModel>> GetRecipientOptionsAsync(string currentUserId)
        {
            return await _userManager.Users
                .Where(u => u.Id != currentUserId && u.LeaveDate == null)
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .Select(u => new NotificationRecipientOptionViewModel
                {
                    Id = u.Id,
                    DisplayName = u.FirstName + " " + u.LastName + " (" + u.Email + ")"
                })
                .ToListAsync();
        }
    }
}
