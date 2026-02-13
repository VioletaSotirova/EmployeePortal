using EmployeePortal.Data.Models;

namespace EmployeePortal.Data.Repositories.Interfaces
{
    public interface ILeaveSummaryRepository
    {
        Task<EmployeeLeaveSummary?> GetByIdAsync(int id);
        Task<IEnumerable<EmployeeLeaveSummary>> GetByEmployeeIdAsync(string employeeId);
        Task<EmployeeLeaveSummary?> GetByEmployeeYearAndTypeAsync(string employeeId, int year, int leaveTypeId);
        Task AddAsync(EmployeeLeaveSummary leaveRequest);
        void Update(EmployeeLeaveSummary leaveRequest);
        Task SaveChangesAsync();
    }
}
