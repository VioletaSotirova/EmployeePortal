using EmployeePortal.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePortal.Data.Repositories.Interfaces
{
    public interface ILeaveRequestRepository
    {
        Task<LeaveRequest> GetByIdAsync(int id);
        Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(string employeeId);
        Task AddAsync(LeaveRequest leaveRequest);
        Task UpdateAsync(LeaveRequest leaveRequest);
        Task SaveAsync();
        Task DeleteAsync(int id);
    }
}
