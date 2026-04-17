using EmployeePortal.Data.Models;

namespace EmployeePortal.Services.Data
{
    /// <summary>
    /// Annual entitlement for leave summaries: paid annual (CountsTowardAnnualLeave) uses hire-based proration;
    /// other types (e.g. sick, unpaid) use full DefaultDaysPerYear for the year without proration.
    /// </summary>
    public static class LeaveEntitlementCalculator
    {
        public static int GetAnnualEntitlementDays(ApplicationUser user, LeaveType leaveType, int year)
        {
            if (leaveType.CountsTowardAnnualLeave)
            {
                return CalculateProportionalDaysForYear(user, leaveType, year);
            }

            return Math.Max(0, leaveType.DefaultDaysPerYear);
        }

        /// <summary>
        /// Proportional leave days for the year based on hire date and optional leave date.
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
