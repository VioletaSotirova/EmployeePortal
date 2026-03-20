using EmployeePortal.Data.Models;

namespace EmployeePortal.Services.Data.Interfaces
{
    public interface ILeaveSummaryService
    {
        /// <summary>
        /// Ensures leave summary exists for the given user, year and leave type.
        /// Uses proportional days for partial year (hire/leave) and carryover only for types that count toward annual leave (max 5 days).
        /// Returns the existing or newly created summary.
        /// </summary>
        Task<EmployeeLeaveSummary> EnsureSummaryForUserYearAndTypeAsync(string userId, int year, int leaveTypeId);

        /// <summary>
        /// Ensures summaries for all active leave types for the given user and year.
        /// Call this when visualizing leave so users who haven't logged in still get summaries.
        /// </summary>
        Task EnsureSummariesForUserAndYearAsync(string userId, int year);

        /// <summary>
        /// Ensures summaries for all active employees for the given year (e.g. run at start of year by a background job).
        /// </summary>
        Task EnsureSummariesForYearForAllEmployeesAsync(int year);

        /// <summary>
        /// Ensures summaries for current year for the user (kept for backward compatibility; prefer EnsureSummariesForUserAndYearAsync).
        /// </summary>
        Task EnsureYearlySummariesAsync(string userId);

        // ILeaveSummaryService
        Task<IReadOnlyList<EmployeeLeaveSummary>> GetSummariesForUserAsync(string userId);
    }
}
