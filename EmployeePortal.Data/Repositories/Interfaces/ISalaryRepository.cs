using EmployeePortal.Data.Models;

namespace EmployeePortal.Data.Repositories.Interfaces
{
    public interface ISalaryRepository
    {
        Task<IReadOnlyList<int>> GetAvailableYearsForEmployeeAsync(string employeeId);
        Task<IReadOnlyList<Salary>> GetForEmployeeYearAsync(string employeeId, int year);
        Task<IReadOnlyList<Salary>> GetForEmployeesMonthAsync(IReadOnlyCollection<string> employeeIds, DateTime monthStart);
        Task<IReadOnlyList<Salary>> GetLatestForEmployeesAsync(IReadOnlyCollection<string> employeeIds);
        Task<Salary?> GetByEmployeeAndMonthAsync(string employeeId, DateTime monthStart);
        Task<Salary?> GetLatestForEmployeeAsync(string employeeId);
        Task<IReadOnlyList<Salary>> GetDepartmentSalariesForMonthAsync(int departmentId, DateTime monthStart);
        Task<Salary?> GetByIdAsync(int salaryId);
        Task AddAsync(Salary salary);
        Task AddBonusAsync(Bonus bonus);
        Task<bool> AnyBonusOfTypeForSalaryIdsAsync(IReadOnlyCollection<int> salaryIds, int bonusTypeId);
        void Update(Salary salary);
        Task SaveChangesAsync();
    }
}
