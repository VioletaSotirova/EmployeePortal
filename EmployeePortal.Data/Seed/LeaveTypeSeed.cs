using EmployeePortal.Data.Models;

namespace EmployeePortal.Data.Seed
{
    public class LeaveTypeSeed
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (context.LeaveTypes.Any())
            {
                return;
            }

            var leaveTypes = new List<LeaveType>
            {
                new LeaveType
                {
                    Name = "Paid Leave",
                    DefaultDaysPerYear = 20,
                    CountsTowardAnnualLeave = true,
                    IsActive = true
                },
                new LeaveType
                {
                    Name = "Sick Leave",
                    DefaultDaysPerYear = 10,
                    CountsTowardAnnualLeave = false,
                    IsActive = true
                },
                new LeaveType
                {
                    Name = "Unpaid Leave",
                    DefaultDaysPerYear = 0,
                    CountsTowardAnnualLeave = false,
                    IsActive = true
                }
            };

            await context.LeaveTypes.AddRangeAsync(leaveTypes);
            await context.SaveChangesAsync();
        }
    }
}
