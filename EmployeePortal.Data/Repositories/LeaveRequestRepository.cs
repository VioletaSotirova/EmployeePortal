using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Data.Repositories
{
    public class LeaveRequestRepository : ILeaveRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public LeaveRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(LeaveRequest leaveRequest)
        {
            await _context.LeaveRequests.AddAsync(leaveRequest);

        }

        public async Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(string employeeId)
        {
            var leaveRequests = await _context.LeaveRequests
                .Where(lr => lr.EmployeeId == employeeId)
                .Include(lr => lr.LeaveType)
                .ToListAsync();

            return leaveRequests;
        }

        public async Task<LeaveRequest> GetByIdAsync(int id)
        {
            var leaveRequest = await _context.LeaveRequests
                .Include(lr => lr.LeaveType)
                .FirstOrDefaultAsync(lr => lr.Id == id);

            return leaveRequest;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(LeaveRequest leaveRequest)
        {
            _context.LeaveRequests.Update(leaveRequest);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.LeaveRequests.FindAsync(id);

            if (entity != null)
            {
                _context.LeaveRequests.Remove(entity);
            }
        }

        public async Task<IEnumerable<LeaveRequest>> GetAllAsync()
        {
            await _context.LeaveRequests
                .Include(lr => lr.LeaveType)
                .ToListAsync();

            return await _context.LeaveRequests.ToListAsync();
        }

        public async Task<LeaveRequest?> GetForApprovalAsync(int id)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.Employee)
                    .ThenInclude(e => e.LeaveSummaries)
                .FirstOrDefaultAsync(lr => lr.Id == id);
        }

        public async Task<LeaveRequest> GetForCancelAsync(int id)
        {
           return await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .ThenInclude(e => e.LeaveSummaries)
                .FirstOrDefaultAsync(lr => lr.Id == id);
        }
    }
}
