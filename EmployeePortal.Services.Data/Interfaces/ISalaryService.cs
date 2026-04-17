using EmployeePortal.Web.ViewModels.SalaryViewModels;

namespace EmployeePortal.Services.Data.Interfaces
{
    public interface ISalaryService
    {
        Task<SalaryHistoryPageViewModel> GetEmployeeHistoryAsync(string employeeId, int? year);
        Task MarkAsPaidAsync(int salaryId, string paidByUserId);
    }
}
