namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class SalaryMonthRowViewModel
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; } = null!;
        public bool HasRecord { get; set; }

        public decimal BaseSalary { get; set; }
        public decimal TotalBonus { get; set; }
        public decimal TotalAmount { get; set; }

        public bool IsPaid { get; set; }
        public DateTime? PaidOn { get; set; }
    }
}
