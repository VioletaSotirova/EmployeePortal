using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories;
using EmployeePortal.Data.Repositories.Interfaces;
using EmployeePortal.Services.Data.Interfaces;

namespace EmployeePortal.Services.Data
{
    public class LeaveSummaryService : ILeaveSummaryService
    {
        private readonly ILeaveSummaryRepository _leaveSummaryRepository;
        private readonly IApplicationUserRepository _userRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;

        public LeaveSummaryService(ILeaveSummaryRepository leaveSummaryRepository, IApplicationUserRepository userRepository,
            ILeaveTypeRepository leaveTypeRepository)
        {
            this._leaveSummaryRepository = leaveSummaryRepository;
            this._userRepository = userRepository;
            this._leaveTypeRepository = leaveTypeRepository;
        }
        public async Task EnsureYearlySummariesAsync(string userId)
        {
            var currentYear = DateTime.UtcNow.Year;

            var previousYear = currentYear - 1;

            var user = await _userRepository
                .GetByIdWithLeaveSummariesAsync(userId);

            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            var leaveTypes = await _leaveTypeRepository.GetAllLeaveTypesAsync();

            foreach (var leaveType in leaveTypes)
            {
                var exists = user.LeaveSummaries
                    .Any(s => s.LeaveTypeId == leaveType.Id
                           && s.Year == currentYear);

                if (!exists)
                {
                    var previousYearSummary = user.LeaveSummaries
                        .FirstOrDefault(s => s.LeaveTypeId == leaveType.Id
                           && s.Year == previousYear);

                    int carryOver = 0;

                    if (previousYearSummary != null)
                    {
                        carryOver = previousYearSummary.TotalDays - previousYearSummary.UsedDays;

                        if (carryOver < 0)
                        {
                            carryOver = 0; 
                        }
                        else if (carryOver >= 5)
                        {
                            carryOver = 5;
                        }                        
                    }
                    var summary = new EmployeeLeaveSummary
                    {
                        ApplicationUserId = user.Id,
                        LeaveTypeId = leaveType.Id,
                        Year = currentYear,
                        TotalDays = leaveType.DefaultDaysPerYear + carryOver,
                        UsedDays = 0
                    };

                    user.LeaveSummaries.Add(summary);
                    _leaveSummaryRepository.SaveChangesAsync();
                }
            }
        }
    }
}
