namespace EmployeePortal.Web.ViewModels
{
    public class LeaveSummaryPageViewModel
    {
        public int CurrentYear { get; set; }
        public IList<LeaveSummaryItemViewModel> CurrentYearSummaries { get; set; } = new List<LeaveSummaryItemViewModel>();

        public int PreviousYear { get; set; }
        public IList<LeaveSummaryItemViewModel> PreviousYearSummaries { get; set; } = new List<LeaveSummaryItemViewModel>();
    }
}
