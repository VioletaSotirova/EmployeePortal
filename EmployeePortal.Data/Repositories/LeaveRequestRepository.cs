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
            await _context.SaveChangesAsync();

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
                .Include(lr => lr.Employee)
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
            await _context.SaveChangesAsync();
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
            return await _context.LeaveRequests
                 .Include(lr => lr.LeaveType)
                 .Include(lr => lr.Employee)
                 .ToListAsync();
        }
        public async Task<LeaveRequest?> GetForProcessingAsync(int id)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.LeaveType)
                .Include(lr => lr.Employee)
                .ThenInclude(e => e.LeaveSummaries)
                .FirstOrDefaultAsync(lr => lr.Id == id);
        }
        public async Task<LeaveRequest?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.LeaveRequests
                .Include(lr => lr.LeaveType)
                .Include(lr => lr.Employee)
                .FirstOrDefaultAsync(lr => lr.Id == id);
        }

        public async Task<bool> HasOverlappingRequestAsync(string employeeId, DateTime startDate, DateTime endDate)
        {
            return await _context.LeaveRequests
                .AnyAsync(lr =>
                lr.EmployeeId == employeeId &&
                lr.Status != LeaveRequestStatus.Cancelled &&
                lr.StartDate <= endDate &&
                lr.EndDate >= startDate);
        }
        public async Task<bool> HasOverlappingRequestAsync(string employeeId, DateTime startDate, DateTime endDate, int? excludeRequestId)
        {
            return await _context.LeaveRequests
                .AnyAsync(lr =>
                    lr.EmployeeId == employeeId &&
                    lr.Status != LeaveRequestStatus.Cancelled &&
                    (excludeRequestId == null || lr.Id != excludeRequestId) &&
                    lr.StartDate <= endDate &&
                    lr.EndDate >= startDate);
        }
    }
}
