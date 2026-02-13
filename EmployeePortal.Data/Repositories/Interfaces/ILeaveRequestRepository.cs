using EmployeePortal.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePortal.Data.Repositories.Interfaces
{
    public interface ILeaveRequestRepository
    {
        Task<LeaveRequest> GetByIdAsync(int id);
        Task<LeaveRequest?> GetForApprovalAsync(int id);
        Task<IEnumerable<LeaveRequest>> GetAllAsync();
        Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(string employeeId);
        Task AddAsync(LeaveRequest leaveRequest);
        Task UpdateAsync(LeaveRequest leaveRequest);
        Task SaveChangesAsync();
        Task DeleteAsync(int id);
        Task<LeaveRequest> GetForCancelAsync(int id);
    }
}
