using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeePortal.Data.Models
{
    public class Salary
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EmployeeId { get; set; } = null!;

        [ForeignKey(nameof(EmployeeId))]
        public ApplicationUser Employee { get; set; } = null!;

        [Required]
        [Range(0, 100000)]
        public decimal BaseSalary { get; set; }

        [Required]
        public DateTime SalaryMonth { get; set; }

        public decimal TotalBonus { get; set; }

        // v1 payroll state: notifications are sent only when a salary is marked as paid.
        public bool IsPaid { get; set; } = false;

        public DateTime? PaidOn { get; set; }

        public decimal TotalAmount => BaseSalary + TotalBonus;

        public ICollection<Bonus> Bonuses { get; set; } = new HashSet<Bonus>();
    }
}
