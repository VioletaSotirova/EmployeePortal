using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeePortal.Data.Models
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string RecipientId { get; set; } = null!;

        [ForeignKey(nameof(RecipientId))]
        public ApplicationUser Recipient { get; set; } = null!;

        public string? SenderId { get; set; }

        [ForeignKey(nameof(SenderId))]
        public ApplicationUser? Sender { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string Message { get; set; } = null!;

        [Required]
        public NotificationType Type { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }

    public enum NotificationType
    {
        LeaveRequestApproved = 1,
        LeaveRequestRejected = 2,
        PersonalMessage = 3,
        SalaryPaid = 4
    }
}
