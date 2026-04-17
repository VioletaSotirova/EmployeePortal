using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels.SalaryViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EmployeePortal.Web.Controllers
{
    [Authorize(Roles = "HR, Admin")]
    public class SalaryAdminController : Controller
    {
        private readonly IPayrollAdminService _payrollAdminService;

        public SalaryAdminController(IPayrollAdminService payrollAdminService)
        {
            _payrollAdminService = payrollAdminService;
        }

        [HttpGet]
        public async Task<IActionResult> BonusTypes()
        {
            ViewBag.BonusTypes = await _payrollAdminService.GetActiveBonusTypesAsync();
            return View(new BonusTypeCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BonusTypes(BonusTypeCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.BonusTypes = await _payrollAdminService.GetActiveBonusTypesAsync();
                return View(model);
            }

            try
            {
                await _payrollAdminService.CreateBonusTypeAsync(model.Name);
                TempData["SuccessMessage"] = "Bonus type created.";
                return RedirectToAction(nameof(BonusTypes));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.BonusTypes = await _payrollAdminService.GetActiveBonusTypesAsync();
                return View(model);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.BonusTypes = await _payrollAdminService.GetActiveBonusTypesAsync();
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> DepartmentBonus()
        {
            var now = DateTime.UtcNow;
            var model = new DepartmentBonusPaymentViewModel
            {
                Year = now.Year,
                Month = now.Month,
                Departments = await _payrollAdminService.GetActiveDepartmentsAsync(),
                BonusTypes = await _payrollAdminService.GetActiveBonusTypesAsync()
            };

            ViewBag.PaySalaryModel = new DepartmentSalaryPaymentViewModel
            {
                Year = now.Year,
                Month = now.Month,
                Departments = model.Departments
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DepartmentBonus(DepartmentBonusPaymentViewModel model)
        {
            model.Departments = await _payrollAdminService.GetActiveDepartmentsAsync();
            model.BonusTypes = await _payrollAdminService.GetActiveBonusTypesAsync();
            ViewBag.PaySalaryModel = new DepartmentSalaryPaymentViewModel
            {
                DepartmentId = model.DepartmentId,
                Year = model.Year,
                Month = model.Month,
                Departments = model.Departments
            };

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            try
            {
                var affected = await _payrollAdminService.PayDepartmentBonusAsync(
                    model.DepartmentId,
                    model.BonusTypeId,
                    model.Amount,
                    model.Year,
                    model.Month,
                    userId,
                    model.ReasonNote);

                TempData["SuccessMessage"] = $"Bonus paid to {affected} employee(s).";
                return RedirectToAction(nameof(DepartmentBonus), new { year = model.Year, month = model.Month });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkDepartmentPaid(DepartmentSalaryPaymentViewModel model)
        {
            model.Departments = await _payrollAdminService.GetActiveDepartmentsAsync();
            var bonusModel = new DepartmentBonusPaymentViewModel
            {
                DepartmentId = model.DepartmentId,
                Year = model.Year,
                Month = model.Month,
                Departments = model.Departments,
                BonusTypes = await _payrollAdminService.GetActiveBonusTypesAsync()
            };
            ViewBag.PaySalaryModel = model;

            if (!ModelState.IsValid)
            {
                return View("DepartmentBonus", bonusModel);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            try
            {
                var affected = await _payrollAdminService.MarkDepartmentSalariesAsPaidAsync(
                    model.DepartmentId,
                    model.Year,
                    model.Month,
                    userId);

                TempData["SuccessMessage"] = $"Marked {affected} salary record(s) as paid.";
                return RedirectToAction(nameof(DepartmentBonus), new { year = model.Year, month = model.Month });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("DepartmentBonus", bonusModel);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("DepartmentBonus", bonusModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> UserDepartments()
        {
            var model = await _payrollAdminService.GetUserDepartmentAssignmentsAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UserDepartments(UserDepartmentUpdateViewModel model)
        {
            try
            {
                await _payrollAdminService.UpdateUserDepartmentAsync(model.UserId, model.DepartmentId);
                TempData["SuccessMessage"] = "User department updated.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(UserDepartments));
        }

        [HttpGet]
        public async Task<IActionResult> SalarySetup(int? year = null, int? month = null, int? departmentId = null)
        {
            var now = DateTime.UtcNow;
            var model = await _payrollAdminService.GetEmployeeSalarySetupAsync(
                year ?? now.Year,
                month ?? now.Month,
                departmentId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveSalary(EmployeeSalaryUpdateViewModel model)
        {
            try
            {
                await _payrollAdminService.UpsertEmployeeBaseSalaryAsync(
                    model.UserId,
                    model.Year,
                    model.Month,
                    model.BaseSalary);

                TempData["SuccessMessage"] = "Base salary saved.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(SalarySetup), new { year = model.Year, month = model.Month, departmentId = model.DepartmentId });
        }
    }
}
