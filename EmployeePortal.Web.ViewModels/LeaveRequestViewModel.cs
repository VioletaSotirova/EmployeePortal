namespace EmployeePortal.Web.ViewModels
{
    public class LeaveRequestViewModel
    {
        public int Id { get; set; }
        public string LeaveTypeName { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
    }
}
