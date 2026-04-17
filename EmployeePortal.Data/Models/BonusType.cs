using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Data.Models
{
    public class BonusType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public ICollection<Bonus> Bonuses { get; set; } = new HashSet<Bonus>();
    }
}
