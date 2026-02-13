using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Data.Repositories
{
    public class LeaveTypeRepository : ILeaveTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public LeaveTypeRepository(ApplicationDbContext context)
        {
           this._context = context;
        }

        public async Task<LeaveType?> GetLeaveTypeByIdAsync(int id)
        {
            var leaveType = await _context.LeaveTypes
                .FirstOrDefaultAsync(lt => lt.Id == id);
            return leaveType;
        }

        public async Task<IEnumerable<LeaveType>> GetAllLeaveTypesAsync()
        {
            var leaveTypes = await _context.LeaveTypes
                .Include(lt => lt.LeaveSummaries)
                .Include(lt => lt.LeaveRequests)
                .ToListAsync();
            return leaveTypes;
        }
    }
}
