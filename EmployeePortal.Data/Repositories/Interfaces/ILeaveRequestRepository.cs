using EmployeePortal.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePortal.Data.Repositories.Interfaces
{
    public interface ILeaveRequestRepository
    {
        Task<LeaveRequest> GetByIdAsync(int id);
<<<<<<< HEAD
        Task<LeaveRequest?> GetForProcessingAsync(int id);
        Task<IEnumerable<LeaveRequest>> GetAllAsync();
        Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(string employeeId);
        Task<LeaveRequest?> GetByIdWithDetailsAsync(int id);
        Task<bool> HasOverlappingRequestAsync(string employeeId, DateTime startDate, DateTime endDate);
        Task<bool> HasOverlappingRequestAsync(string employeeId, DateTime startDate, DateTime endDate, int? excludeRequestId);
        Task AddAsync(LeaveRequest leaveRequest);
        Task UpdateAsync(LeaveRequest leaveRequest);
        Task SaveChangesAsync();
=======
        Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(string employeeId);
        Task AddAsync(LeaveRequest leaveRequest);
        Task UpdateAsync(LeaveRequest leaveRequest);
        Task SaveAsync();
>>>>>>> 9f56fdebfd7b763342be64c27579fe97c0d99a86
        Task DeleteAsync(int id);
    }
}
