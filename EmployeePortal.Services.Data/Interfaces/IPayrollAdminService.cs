using EmployeePortal.Web.ViewModels.SalaryViewModels;

namespace EmployeePortal.Services.Data.Interfaces
{
    public interface IPayrollAdminService
    {
        Task<IReadOnlyList<DepartmentOptionViewModel>> GetActiveDepartmentsAsync();
        Task<IReadOnlyList<BonusTypeOptionViewModel>> GetActiveBonusTypesAsync();
        Task CreateBonusTypeAsync(string name);
        Task<int> PayDepartmentBonusAsync(
            int departmentId,
            int bonusTypeId,
            decimal amount,
            int year,
            int month,
            string paidByUserId,
            string? reasonNote);
        Task<int> MarkDepartmentSalariesAsPaidAsync(
            int departmentId,
            int year,
            int month,
            string paidByUserId);
        Task<EmployeeSalarySetupPageViewModel> GetEmployeeSalarySetupAsync(int year, int month, int? departmentId);
        Task UpsertEmployeeBaseSalaryAsync(string userId, int year, int month, decimal baseSalary);
        Task<UserDepartmentAssignmentPageViewModel> GetUserDepartmentAssignmentsAsync();
        Task UpdateUserDepartmentAsync(string userId, int? departmentId);
    }
}
