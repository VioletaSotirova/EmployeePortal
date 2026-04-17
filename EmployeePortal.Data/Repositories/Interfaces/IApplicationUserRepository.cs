using EmployeePortal.Data.Models;

namespace EmployeePortal.Data.Repositories.Interfaces
{
    public interface IApplicationUserRepository
    {
        Task<ApplicationUser?> GetByIdAsync(string id);
        Task<ApplicationUser?> GetByIdWithLeaveSummariesAsync(string id);
        Task<IEnumerable<ApplicationUser>> GetAllWithDetailsAsync();
        Task<ApplicationUser?> GetByIdWithDetailsAsync(string id);
        Task<IEnumerable<ApplicationUser>> GetActiveUsersAsync();
        Task<IEnumerable<ApplicationUser>> GetActiveUsersByDepartmentAsync(int departmentId);
        Task<ApplicationUser?> GetByIdWithLeaveRequestsAsync(string id);
        Task<IEnumerable<ApplicationUser>> GetAllAsync();
        void Update(ApplicationUser user);
        Task SaveChangesAsync();
    }
}
