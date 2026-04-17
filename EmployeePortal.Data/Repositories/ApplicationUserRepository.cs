using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Data.Repositories
{
    public class ApplicationUserRepository : IApplicationUserRepository
    {
        private readonly ApplicationDbContext _context;

        public ApplicationUserRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();

        }
        public async Task<IEnumerable<ApplicationUser>> GetActiveUsersAsync()
        {
            return await _context.Users
                .Where(u => u.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<ApplicationUser>> GetActiveUsersByDepartmentAsync(int departmentId)
        {
            return await _context.Users
                .Where(u => u.LeaveDate == null && u.DepartmentId == departmentId)
                .ToListAsync();
        }


        public async Task<ApplicationUser?> GetByIdWithLeaveRequestsAsync(string id)
        {
            return await _context.Users
                .Include(u => u.LeaveRequests)
                .FirstOrDefaultAsync(u => u.Id == id);
        }


        public async Task<ApplicationUser?> GetByIdAsync(string id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<ApplicationUser?> GetByIdWithLeaveSummariesAsync(string id)
        {
            return await _context.Users
                .Include(u => u.LeaveSummaries)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(ApplicationUser user)
        {
             _context.Users.Update(user);
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllWithDetailsAsync()
        {
            return await _context.Users
                .Include(u => u.LeaveSummaries)
                .Include(u => u.LeaveRequests)
                .ToListAsync();
        }

        public async Task<ApplicationUser?> GetByIdWithDetailsAsync(string id)
        {
            return await _context.Users
                .Include(u => u.LeaveSummaries)
                .Include(u => u.LeaveRequests)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
