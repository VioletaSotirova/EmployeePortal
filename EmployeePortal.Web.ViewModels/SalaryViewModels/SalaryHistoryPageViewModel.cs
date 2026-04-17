namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class SalaryHistoryPageViewModel
    {
        public int SelectedYear { get; set; }
        public IReadOnlyList<int> AvailableYears { get; set; } = Array.Empty<int>();
        public IReadOnlyList<SalaryMonthRowViewModel> Months { get; set; } = Array.Empty<SalaryMonthRowViewModel>();
        public decimal AnnualIncome { get; set; }
    }
}
