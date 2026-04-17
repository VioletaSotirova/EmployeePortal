using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Data.Repositories
{
    public class SalaryRepository : ISalaryRepository
    {
        private readonly ApplicationDbContext _context;

        public SalaryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<int>> GetAvailableYearsForEmployeeAsync(string employeeId)
        {
            return await _context.Salaries
                .AsNoTracking()
                .Where(s => s.EmployeeId == employeeId)
                .Select(s => s.SalaryMonth.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Salary>> GetForEmployeeYearAsync(string employeeId, int year)
        {
            return await _context.Salaries
                .AsNoTracking()
                .Where(s => s.EmployeeId == employeeId && s.SalaryMonth.Year == year)
                .OrderBy(s => s.SalaryMonth)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Salary>> GetForEmployeesMonthAsync(IReadOnlyCollection<string> employeeIds, DateTime monthStart)
        {
            if (employeeIds.Count == 0)
            {
                return Array.Empty<Salary>();
            }

            return await _context.Salaries
                .Where(s => employeeIds.Contains(s.EmployeeId) && s.SalaryMonth == monthStart)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Salary>> GetLatestForEmployeesAsync(IReadOnlyCollection<string> employeeIds)
        {
            if (employeeIds.Count == 0)
            {
                return Array.Empty<Salary>();
            }

            return await _context.Salaries
                .Where(s => employeeIds.Contains(s.EmployeeId))
                .OrderByDescending(s => s.SalaryMonth)
                .ToListAsync();
        }

        public async Task<Salary?> GetByEmployeeAndMonthAsync(string employeeId, DateTime monthStart)
        {
            return await _context.Salaries
                .FirstOrDefaultAsync(s => s.EmployeeId == employeeId && s.SalaryMonth == monthStart);
        }

        public async Task<Salary?> GetLatestForEmployeeAsync(string employeeId)
        {
            return await _context.Salaries
                .Where(s => s.EmployeeId == employeeId)
                .OrderByDescending(s => s.SalaryMonth)
                .FirstOrDefaultAsync();
        }

        public async Task<IReadOnlyList<Salary>> GetDepartmentSalariesForMonthAsync(int departmentId, DateTime monthStart)
        {
            return await _context.Salaries
                .Where(s => s.SalaryMonth == monthStart && s.Employee.DepartmentId == departmentId)
                .ToListAsync();
        }

        public async Task<Salary?> GetByIdAsync(int salaryId)
        {
            return await _context.Salaries.FirstOrDefaultAsync(s => s.Id == salaryId);
        }

        public async Task AddAsync(Salary salary)
        {
            await _context.Salaries.AddAsync(salary);
        }

        public async Task AddBonusAsync(Bonus bonus)
        {
            await _context.Bonuses.AddAsync(bonus);
        }

        public async Task<bool> AnyBonusOfTypeForSalaryIdsAsync(IReadOnlyCollection<int> salaryIds, int bonusTypeId)
        {
            if (salaryIds.Count == 0)
            {
                return false;
            }

            return await _context.Bonuses
                .AnyAsync(b => salaryIds.Contains(b.SalaryId) && b.BonusTypeId == bonusTypeId);
        }

        public void Update(Salary salary)
        {
            _context.Salaries.Update(salary);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
