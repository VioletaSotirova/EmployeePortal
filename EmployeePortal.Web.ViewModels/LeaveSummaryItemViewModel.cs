namespace EmployeePortal.Web.ViewModels
{
    public class LeaveSummaryItemViewModel
    {
        public string LeaveTypeName { get; set; } = null!;
        public int Year { get; set; }
        public int TotalDays { get; set; }
        public int UsedDays { get; set; }
        public int RemainingDays => TotalDays - UsedDays;
    }
}
