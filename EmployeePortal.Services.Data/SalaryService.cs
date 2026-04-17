using EmployeePortal.Data.Repositories.Interfaces;
using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels.SalaryViewModels;
using EmployeePortal.Data.Models;

namespace EmployeePortal.Services.Data
{
    public class SalaryService : ISalaryService
    {
        private readonly ISalaryRepository _salaryRepository;
        private readonly INotificationService _notificationService;

        public SalaryService(ISalaryRepository salaryRepository, INotificationService notificationService)
        {
            _salaryRepository = salaryRepository;
            _notificationService = notificationService;
        }

        public async Task<SalaryHistoryPageViewModel> GetEmployeeHistoryAsync(string employeeId, int? year)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new ArgumentException("Employee id cannot be empty.", nameof(employeeId));
            }

            var availableYears = await _salaryRepository.GetAvailableYearsForEmployeeAsync(employeeId);
            var selectedYear = ResolveSelectedYear(availableYears, year);

            var salaries = await _salaryRepository.GetForEmployeeYearAsync(employeeId, selectedYear);

            // Build a fixed 12-month grid so missing months are explicit in the UI.
            var monthRows = Enumerable.Range(1, 12)
                .Select(month =>
                {
                    var salary = salaries.FirstOrDefault(s => s.SalaryMonth.Month == month);

                    return new SalaryMonthRowViewModel
                    {
                        MonthNumber = month,
                        MonthName = new DateTime(selectedYear, month, 1).ToString("MMMM"),
                        HasRecord = salary != null,
                        BaseSalary = salary?.BaseSalary ?? 0m,
                        TotalBonus = salary?.TotalBonus ?? 0m,
                        TotalAmount = salary?.TotalAmount ?? 0m,
                        IsPaid = salary?.IsPaid ?? false,
                        PaidOn = salary?.PaidOn
                    };
                })
                .ToList();

            return new SalaryHistoryPageViewModel
            {
                SelectedYear = selectedYear,
                AvailableYears = availableYears,
                Months = monthRows,
                AnnualIncome = monthRows.Where(m => m.HasRecord).Sum(m => m.TotalAmount)
            };
        }

        public async Task MarkAsPaidAsync(int salaryId, string paidByUserId)
        {
            if (salaryId <= 0)
            {
                throw new ArgumentException("Invalid salary id.", nameof(salaryId));
            }

            if (string.IsNullOrWhiteSpace(paidByUserId))
            {
                throw new ArgumentException("Paid by user id cannot be empty.", nameof(paidByUserId));
            }

            var salary = await _salaryRepository.GetByIdAsync(salaryId);
            if (salary == null)
            {
                throw new InvalidOperationException("Salary record not found.");
            }

            if (salary.IsPaid)
            {
                return;
            }

            salary.IsPaid = true;
            salary.PaidOn = DateTime.UtcNow;
            _salaryRepository.Update(salary);
            await _salaryRepository.SaveChangesAsync();

            // Notification is sent only after the payroll row is persisted as paid.
            await _notificationService.CreateAsync(
                salary.EmployeeId,
                "Salary paid",
                $"Your salary for {salary.SalaryMonth:MMMM yyyy} has been marked as paid.",
                NotificationType.SalaryPaid,
                paidByUserId);
        }

        private static int ResolveSelectedYear(IReadOnlyList<int> availableYears, int? requestedYear)
        {
            if (requestedYear.HasValue)
            {
                return requestedYear.Value;
            }

            if (availableYears.Count > 0)
            {
                return availableYears[0];
            }

            return DateTime.UtcNow.Year;
        }
    }
}
