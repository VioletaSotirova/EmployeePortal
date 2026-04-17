using EmployeePortal.Data.Models;

namespace EmployeePortal.Data.Seed
{
    public class DepartmentSeed
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (context.Departments.Any())
            {
                return;
            }

            var departments = new List<Department>
            {
                new Department { Name = "Human Resources", IsActive = true },
                new Department { Name = "Information Technology", IsActive = true },
                new Department { Name = "Finance", IsActive = true },
                new Department { Name = "Operations", IsActive = true },
                new Department { Name = "Sales", IsActive = true }
            };

            await context.Departments.AddRangeAsync(departments);
            await context.SaveChangesAsync();
        }
    }
}
