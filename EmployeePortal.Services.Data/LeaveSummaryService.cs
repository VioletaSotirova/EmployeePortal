using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using EmployeePortal.Services.Data.Interfaces;

namespace EmployeePortal.Services.Data
{
    /// <summary>
    /// Creates/ensures leave summaries with proportional calculation for partial years (hire/leave)
    /// and carryover only for leave types that count toward annual leave (max 5 days).
    /// Maternity (CountsTowardAnnualLeave = false) will not get the 5-day carryover limit.
    /// </summary>
    public class LeaveSummaryService : ILeaveSummaryService
    {
        private const int MaxCarryoverDays = 5;

        private readonly ILeaveSummaryRepository _leaveSummaryRepository;
        private readonly IApplicationUserRepository _userRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;

        public LeaveSummaryService(
            ILeaveSummaryRepository leaveSummaryRepository,
            IApplicationUserRepository userRepository,
            ILeaveTypeRepository leaveTypeRepository)
        {
            _leaveSummaryRepository = leaveSummaryRepository;

            _userRepository = userRepository;
            _leaveTypeRepository = leaveTypeRepository;
        }

        /// <summary>Ensures one summary for user + year + leave type: if missing, calculates proportional days and carryover 
        /// (max 5 when CountsTowardAnnualLeave) and creates the record. Used on Approve and when ensuring summaries for a year.</summary>
        public async Task<EmployeeLeaveSummary> EnsureSummaryForUserYearAndTypeAsync(string userId, int year, int leaveTypeId)
        {
            var existing = await _leaveSummaryRepository.GetByEmployeeYearAndTypeAsync(userId, year, leaveTypeId);
            if (existing != null)
                return existing;

            var user = await _userRepository.GetByIdAsync(userId)
                      ?? throw new InvalidOperationException("User not found.");

            var leaveType = await _leaveTypeRepository.GetLeaveTypeByIdAsync(leaveTypeId)
                           ?? throw new InvalidOperationException("Leave type not found.");

            if (!leaveType.IsActive)
                throw new InvalidOperationException("Leave type is not active.");

            int totalDays = CalculateProportionalDaysForYear(user, leaveType, year);

            int carryover = 0;
            if (leaveType.CountsTowardAnnualLeave)
            {
                var previousSummary = await _leaveSummaryRepository.GetByEmployeeYearAndTypeAsync(userId, year - 1, leaveTypeId);
                if (previousSummary != null)
                {
                    carryover = previousSummary.TotalDays - previousSummary.UsedDays;
                    if (carryover < 0) carryover = 0;
                    else if (carryover > MaxCarryoverDays) carryover = MaxCarryoverDays;
                }
            }

            var summary = new EmployeeLeaveSummary
            {
                ApplicationUserId = userId,
                LeaveTypeId = leaveTypeId,
                Year = year,
                TotalDays = totalDays + carryover,
                UsedDays = 0
            };

            await _leaveSummaryRepository.AddAsync(summary);
            await _leaveSummaryRepository.SaveChangesAsync();

            return summary;
        }

        /// <summary>Ensures summaries for all active leave types for a given user and year; skips years before hire. Used when opening LeaveRequest/Index, Summary and Employee dashboard.</summary>
        public async Task EnsureSummariesForUserAndYearAsync(string userId, int year)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return;

            if (year < user.HireDate.Year)
            {
                return;
            }

            var leaveTypes = (await _leaveTypeRepository.GetAllLeaveTypesAsync())
                .Where(lt => lt.IsActive)
                .ToList();

            foreach (var leaveType in leaveTypes)
            {
                var exists = await _leaveSummaryRepository.GetByEmployeeYearAndTypeAsync(userId, year, leaveType.Id);
                if (exists != null) continue;

                await EnsureSummaryForUserYearAndTypeAsync(userId, year, leaveType.Id);
            }
        }

        /// <summary>Ensures summaries for the given year for all active employees. Intended for a background job at the start of the year.</summary>
        public async Task EnsureSummariesForYearForAllEmployeesAsync(int year)
        {
            var activeUsers = await _userRepository.GetActiveUsersAsync();
            foreach (var user in activeUsers)
            {
                await EnsureSummariesForUserAndYearAsync(user.Id, year);
            }
        }

        /// <summary>Wrapper for the current year – calls EnsureSummariesForUserAndYearAsync(userId, currentYear). Kept for backward compatibility; prefer EnsureSummariesForUserAndYearAsync.</summary>
        public Task EnsureYearlySummariesAsync(string userId)
        {
            var currentYear = DateTime.UtcNow.Year;
            return EnsureSummariesForUserAndYearAsync(userId, currentYear);
        }

        /// <summary>Returns all summaries for a user for display (LeaveRequest/Summary and remaining-days calculation on dashboard). Repository should include LeaveType for names.</summary>
        public async Task<IReadOnlyList<EmployeeLeaveSummary>> GetSummariesForUserAsync(string userId)
        {
            var summaries = await _leaveSummaryRepository.GetByEmployeeIdAsync(userId);

            return summaries.ToList();
        }

        /// <summary>
        /// Calculates proportional leave days for the year based on hire date and optional leave date.
        /// Full year = DefaultDaysPerYear; partial year = proportion of worked period.
        /// </summary>
        private static int CalculateProportionalDaysForYear(ApplicationUser user, LeaveType leaveType, int year)
        {
            var yearStart = new DateTime(year, 1, 1);
            var yearEnd = new DateTime(year, 12, 31);

            if (user.HireDate.Year > year)
                return 0;

            if (user.LeaveDate.HasValue && user.LeaveDate.Value.Year < year)
                return 0;

            var workStart = user.HireDate > yearStart ? user.HireDate : yearStart;
            var workEnd = user.LeaveDate.HasValue && user.LeaveDate.Value < yearEnd
                ? user.LeaveDate.Value
                : yearEnd;

            if (workEnd < workStart)
                return 0;

            var daysInYear = (yearEnd - yearStart).Days + 1;
            var daysWorked = (workEnd - workStart).Days + 1;

            if (daysWorked >= daysInYear)
                return leaveType.DefaultDaysPerYear;

            var proportionalDays = (int)Math.Round(leaveType.DefaultDaysPerYear * (double)daysWorked / daysInYear);
            return Math.Max(0, proportionalDays);
        }
    }
}
