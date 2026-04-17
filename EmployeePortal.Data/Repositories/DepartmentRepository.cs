using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Data.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Department>> GetActiveAsync()
        {
            return await _context.Departments
                .AsNoTracking()
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .ToListAsync();
        }
    }
}
