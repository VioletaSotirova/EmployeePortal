using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using EmployeePortal.Services.Data.Interfaces;

namespace EmployeePortal.Services.Data
{
    /// <summary>
    /// Ensures leave summaries: paid annual leave uses prorated entitlement; other types use full DefaultDaysPerYear.
    /// Carryover (max 5 days) applies only when CountsTowardAnnualLeave is true.
    /// </summary>
    public class LeaveSummaryService : ILeaveSummaryService
    {
        private const int MaxCarryoverDays = 5;
        private const int MinSummaryYear = 2000;
        private const int MaxSummaryYear = 2100;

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
            ValidateSummaryYear(year);

            var existing = await _leaveSummaryRepository.GetByEmployeeYearAndTypeAsync(userId, year, leaveTypeId);
            if (existing != null)
                return existing;

            var user = await _userRepository.GetByIdAsync(userId)
                      ?? throw new InvalidOperationException("User not found.");

            var leaveType = await _leaveTypeRepository.GetLeaveTypeByIdAsync(leaveTypeId)
                           ?? throw new InvalidOperationException("Leave type not found.");

            if (!leaveType.IsActive)
                throw new InvalidOperationException("Leave type is not active.");

            int totalDays = LeaveEntitlementCalculator.GetAnnualEntitlementDays(user, leaveType, year);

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
            ValidateSummaryYear(year);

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
            ValidateSummaryYear(year);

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

        private static void ValidateSummaryYear(int year)
        {
            if (year < MinSummaryYear || year > MaxSummaryYear)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(year),
                    year,
                    $"Calendar year must be between {MinSummaryYear} and {MaxSummaryYear}.");
            }
        }
    }
}
