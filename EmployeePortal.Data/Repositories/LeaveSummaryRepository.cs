using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Data.Repositories
{
    public class LeaveSummaryRepository : ILeaveSummaryRepository
    {
        private readonly ApplicationDbContext _context;

        public LeaveSummaryRepository(ApplicationDbContext context)
        {
            this._context = context;
        }
        public async Task AddAsync(EmployeeLeaveSummary leaveRequest)
        {
            await _context.EmployeeLeavesSummary.AddAsync(leaveRequest);
        }

        public async Task<IEnumerable<EmployeeLeaveSummary>> GetByEmployeeIdAsync(string employeeId)
        {

            return await _context.EmployeeLeavesSummary
                 .Where(x => x.ApplicationUserId == employeeId)
                 .Include(x => x.LeaveType)
                 .ToListAsync();
        }
        public async Task<EmployeeLeaveSummary?> GetByEmployeeYearAndTypeAsync(string employeeId, int year, int leaveTypeId)
        {
            return await _context.EmployeeLeavesSummary
                 .FirstOrDefaultAsync(x => x.ApplicationUserId == employeeId && x.Year == year && x.LeaveTypeId == leaveTypeId);
        }
        public async Task<EmployeeLeaveSummary?> GetByIdAsync(int id)
        {
            return await _context.EmployeeLeavesSummary
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(EmployeeLeaveSummary leaveRequest)
        {
            _context.EmployeeLeavesSummary.Update(leaveRequest);
        }
    }
}
