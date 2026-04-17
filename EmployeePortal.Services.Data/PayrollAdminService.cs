using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using EmployeePortal.Data;
using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels.SalaryViewModels;

namespace EmployeePortal.Services.Data
{
    public class PayrollAdminService : IPayrollAdminService
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IBonusTypeRepository _bonusTypeRepository;
        private readonly IApplicationUserRepository _applicationUserRepository;
        private readonly ISalaryRepository _salaryRepository;
        private readonly ISalaryService _salaryService;
        private readonly ApplicationDbContext _context;

        public PayrollAdminService(
            IDepartmentRepository departmentRepository,
            IBonusTypeRepository bonusTypeRepository,
            IApplicationUserRepository applicationUserRepository,
            ISalaryRepository salaryRepository,
            ISalaryService salaryService,
            ApplicationDbContext context)
        {
            _departmentRepository = departmentRepository;
            _bonusTypeRepository = bonusTypeRepository;
            _applicationUserRepository = applicationUserRepository;
            _salaryRepository = salaryRepository;
            _salaryService = salaryService;
            _context = context;
        }

        public async Task<IReadOnlyList<DepartmentOptionViewModel>> GetActiveDepartmentsAsync()
        {
            var departments = await _departmentRepository.GetActiveAsync();

            return departments.Select(d => new DepartmentOptionViewModel
            {
                Id = d.Id,
                Name = d.Name
            }).ToList();
        }

        public async Task<IReadOnlyList<BonusTypeOptionViewModel>> GetActiveBonusTypesAsync()
        {
            var bonusTypes = await _bonusTypeRepository.GetActiveAsync();

            return bonusTypes.Select(bt => new BonusTypeOptionViewModel
            {
                Id = bt.Id,
                Name = bt.Name
            }).ToList();
        }

        public async Task CreateBonusTypeAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Bonus type name cannot be empty.", nameof(name));
            }

            var normalizedName = name.Trim();
            if (normalizedName.Length > 100)
            {
                throw new ArgumentException("Bonus type name cannot exceed 100 characters.", nameof(name));
            }

            if (await _bonusTypeRepository.ExistsByNameAsync(normalizedName))
            {
                throw new InvalidOperationException("Bonus type already exists.");
            }

            await _bonusTypeRepository.AddAsync(new BonusType
            {
                Name = normalizedName,
                IsActive = true,
                CreatedOn = DateTime.UtcNow
            });
            await _bonusTypeRepository.SaveChangesAsync();
        }

        public async Task<int> PayDepartmentBonusAsync(
            int departmentId,
            int bonusTypeId,
            decimal amount,
            int year,
            int month,
            string paidByUserId,
            string? reasonNote)
        {
            if (departmentId <= 0)
            {
                throw new ArgumentException("Invalid department id.", nameof(departmentId));
            }

            if (bonusTypeId <= 0)
            {
                throw new ArgumentException("Invalid bonus type id.", nameof(bonusTypeId));
            }

            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
            }

            if (year < 2000 || year > 3000)
            {
                throw new ArgumentException("Invalid year.", nameof(year));
            }

            if (month is < 1 or > 12)
            {
                throw new ArgumentException("Invalid month.", nameof(month));
            }

            if (string.IsNullOrWhiteSpace(paidByUserId))
            {
                throw new ArgumentException("Paid by user id cannot be empty.", nameof(paidByUserId));
            }

            var bonusType = await _bonusTypeRepository.GetByIdAsync(bonusTypeId);
            if (bonusType == null || !bonusType.IsActive)
            {
                throw new InvalidOperationException("Bonus type is invalid or inactive.");
            }

            var monthStart = new DateTime(year, month, 1);
            var users = await _applicationUserRepository.GetActiveUsersByDepartmentAsync(departmentId);
            var affectedEmployees = 0;

            var userIds = users.Select(u => u.Id).ToList();
            var salariesForMonth = await _salaryRepository.GetForEmployeesMonthAsync(userIds, monthStart);
            var salaryIdsForMonth = salariesForMonth.Select(s => s.Id).ToList();
            if (await _salaryRepository.AnyBonusOfTypeForSalaryIdsAsync(salaryIdsForMonth, bonusTypeId))
            {
                throw new InvalidOperationException(
                    "This bonus type has already been recorded for the selected month for at least one employee in this department. Different bonus types can still be added for the same month.");
            }

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var user in users)
                {
                    var salary = await _salaryRepository.GetByEmployeeAndMonthAsync(user.Id, monthStart);

                    if (salary == null)
                    {
                        // Keep monthly base stable by copying the most recent known base.
                        var latestSalary = await _salaryRepository.GetLatestForEmployeeAsync(user.Id);
                        salary = new Salary
                        {
                            EmployeeId = user.Id,
                            SalaryMonth = monthStart,
                            BaseSalary = latestSalary?.BaseSalary ?? 0m,
                            TotalBonus = 0m,
                            IsPaid = false
                        };

                        await _salaryRepository.AddAsync(salary);
                        await _salaryRepository.SaveChangesAsync();
                    }

                    var reason = string.IsNullOrWhiteSpace(reasonNote)
                        ? bonusType.Name
                        : reasonNote.Trim();

                    await _salaryRepository.AddBonusAsync(new Bonus
                    {
                        SalaryId = salary.Id,
                        BonusTypeId = bonusTypeId,
                        Amount = amount,
                        Reason = reason.Length <= 200 ? reason : reason[..200]
                    });

                    salary.TotalBonus += amount;
                    _salaryRepository.Update(salary);
                    await _salaryRepository.SaveChangesAsync();
                    affectedEmployees++;
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }

            return affectedEmployees;
        }

        public async Task<int> MarkDepartmentSalariesAsPaidAsync(
            int departmentId,
            int year,
            int month,
            string paidByUserId)
        {
            if (departmentId <= 0)
            {
                throw new ArgumentException("Invalid department id.", nameof(departmentId));
            }

            if (year < 2000 || year > 3000)
            {
                throw new ArgumentException("Invalid year.", nameof(year));
            }

            if (month is < 1 or > 12)
            {
                throw new ArgumentException("Invalid month.", nameof(month));
            }

            if (string.IsNullOrWhiteSpace(paidByUserId))
            {
                throw new ArgumentException("Paid by user id cannot be empty.", nameof(paidByUserId));
            }

            var monthStart = new DateTime(year, month, 1);
            var salaries = await _salaryRepository.GetDepartmentSalariesForMonthAsync(departmentId, monthStart);

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var salary in salaries)
                {
                    await _salaryService.MarkAsPaidAsync(salary.Id, paidByUserId);
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }

            return salaries.Count;
        }

        public async Task<EmployeeSalarySetupPageViewModel> GetEmployeeSalarySetupAsync(int year, int month, int? departmentId)
        {
            if (year < 2000 || year > 3000)
            {
                throw new ArgumentException("Invalid year.", nameof(year));
            }

            if (month is < 1 or > 12)
            {
                throw new ArgumentException("Invalid month.", nameof(month));
            }

            var monthStart = new DateTime(year, month, 1);
            var departments = await GetActiveDepartmentsAsync();
            var departmentMap = departments.ToDictionary(d => d.Id, d => d.Name);

            IEnumerable<ApplicationUser> users = departmentId.HasValue
                ? await _applicationUserRepository.GetActiveUsersByDepartmentAsync(departmentId.Value)
                : await _applicationUserRepository.GetAllAsync();

            var activeUsers = users
                .Where(u => u.LeaveDate == null)
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .ToList();

            var userIds = activeUsers.Select(u => u.Id).ToList();
            var monthSalaries = await _salaryRepository.GetForEmployeesMonthAsync(userIds, monthStart);
            var monthSalaryByUserId = monthSalaries.ToDictionary(s => s.EmployeeId, s => s);

            var latestSalaries = await _salaryRepository.GetLatestForEmployeesAsync(userIds);
            var latestSalaryByUserId = latestSalaries
                .GroupBy(s => s.EmployeeId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.SalaryMonth).First());

            var rows = new List<EmployeeSalarySetupRowViewModel>();
            foreach (var user in activeUsers)
            {
                monthSalaryByUserId.TryGetValue(user.Id, out var salary);
                latestSalaryByUserId.TryGetValue(user.Id, out var latestSalary);
                var baseSalary = salary?.BaseSalary ?? latestSalary?.BaseSalary ?? 0m;

                rows.Add(new EmployeeSalarySetupRowViewModel
                {
                    UserId = user.Id,
                    FullName = $"{user.FirstName} {user.LastName}".Trim(),
                    Email = user.Email ?? string.Empty,
                    DepartmentId = user.DepartmentId,
                    DepartmentName = user.DepartmentId.HasValue && departmentMap.TryGetValue(user.DepartmentId.Value, out var deptName)
                        ? deptName
                        : "No department",
                    BaseSalary = baseSalary,
                    IsPaid = salary?.IsPaid ?? false
                });
            }

            return new EmployeeSalarySetupPageViewModel
            {
                Year = year,
                Month = month,
                DepartmentId = departmentId,
                Departments = departments,
                Employees = rows
            };
        }

        public async Task UpsertEmployeeBaseSalaryAsync(string userId, int year, int month, decimal baseSalary)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User id cannot be empty.", nameof(userId));
            }

            if (year < 2000 || year > 3000)
            {
                throw new ArgumentException("Invalid year.", nameof(year));
            }

            if (month is < 1 or > 12)
            {
                throw new ArgumentException("Invalid month.", nameof(month));
            }

            if (baseSalary < 0)
            {
                throw new ArgumentException("Base salary cannot be negative.", nameof(baseSalary));
            }

            var monthStart = new DateTime(year, month, 1);
            var salary = await _salaryRepository.GetByEmployeeAndMonthAsync(userId, monthStart);

            if (salary == null)
            {
                salary = new Salary
                {
                    EmployeeId = userId,
                    SalaryMonth = monthStart,
                    BaseSalary = baseSalary,
                    TotalBonus = 0m,
                    IsPaid = false
                };

                await _salaryRepository.AddAsync(salary);
                await _salaryRepository.SaveChangesAsync();
                return;
            }

            // Protect paid rows from accidental overwrite.
            if (salary.IsPaid)
            {
                throw new InvalidOperationException("Cannot edit base salary for a paid month.");
            }

            salary.BaseSalary = baseSalary;
            _salaryRepository.Update(salary);
            await _salaryRepository.SaveChangesAsync();
        }

        public async Task<UserDepartmentAssignmentPageViewModel> GetUserDepartmentAssignmentsAsync()
        {
            var departments = await GetActiveDepartmentsAsync();
            var users = await _applicationUserRepository.GetAllAsync();

            var rows = users
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .Select(u => new UserDepartmentRowViewModel
                {
                    UserId = u.Id,
                    FullName = $"{u.FirstName} {u.LastName}".Trim(),
                    Email = u.Email ?? string.Empty,
                    DepartmentId = u.DepartmentId,
                    IsActive = u.LeaveDate == null
                })
                .ToList();

            return new UserDepartmentAssignmentPageViewModel
            {
                Departments = departments,
                Users = rows
            };
        }

        public async Task UpdateUserDepartmentAsync(string userId, int? departmentId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User id cannot be empty.", nameof(userId));
            }

            if (departmentId.HasValue && departmentId.Value <= 0)
            {
                throw new ArgumentException("Invalid department id.", nameof(departmentId));
            }

            var user = await _applicationUserRepository.GetByIdAsync(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            if (departmentId.HasValue)
            {
                var departmentExists = (await _departmentRepository.GetActiveAsync()).Any(d => d.Id == departmentId.Value);
                if (!departmentExists)
                {
                    throw new InvalidOperationException("Department not found or inactive.");
                }
            }

            user.DepartmentId = departmentId;
            _applicationUserRepository.Update(user);
            await _applicationUserRepository.SaveChangesAsync();
        }
    }
}
