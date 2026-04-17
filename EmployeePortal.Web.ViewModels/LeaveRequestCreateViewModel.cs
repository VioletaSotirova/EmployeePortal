using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Web.ViewModels
{
    public class LeaveRequestCreateViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Please select a leave type.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a leave type.")]
        public int SelectedLeaveTypeId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public List<LeaveTypeDropdownViewModel> LeaveTypes { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate < StartDate)
            {
                yield return new ValidationResult(
                    "End date cannot be earlier than start date.",
                    new[] { nameof(EndDate) });
            }
        }
    }
}
