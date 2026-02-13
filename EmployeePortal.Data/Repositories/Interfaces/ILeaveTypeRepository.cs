using EmployeePortal.Data.Models;

namespace EmployeePortal.Data.Repositories.Interfaces
{
    public interface ILeaveTypeRepository
    {
        Task <IEnumerable<LeaveType>> GetAllLeaveTypesAsync();
        Task<LeaveType?> GetLeaveTypeByIdAsync (int id);
    }
}
