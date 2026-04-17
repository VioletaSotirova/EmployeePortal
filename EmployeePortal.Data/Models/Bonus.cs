using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeePortal.Data.Models
{
    public class Bonus
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SalaryId { get; set; }

        [ForeignKey(nameof(SalaryId))]
        public Salary Salary { get; set; } = null!;

        [Required]
        public int BonusTypeId { get; set; }

        [ForeignKey(nameof(BonusTypeId))]
        public BonusType BonusType { get; set; } = null!;

        [Required]
        [Range(0, 50000)]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(200)]
        public string Reason { get; set; } = null!;
    }
}
