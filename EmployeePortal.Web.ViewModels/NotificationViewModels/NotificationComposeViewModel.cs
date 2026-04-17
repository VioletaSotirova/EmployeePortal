using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Web.ViewModels.NotificationViewModels
{
    public class NotificationComposeViewModel
    {
        [Required]
        public string RecipientId { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string Message { get; set; } = null!;

        public List<NotificationRecipientOptionViewModel> Recipients { get; set; } = new();
    }
}
