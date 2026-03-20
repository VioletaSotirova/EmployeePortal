using EmployeePortal.Web.ViewModels;

namespace EmployeePortal.Services.Data.Interfaces
{
    public interface ILeaveRequestService
    {
        Task<IEnumerable<LeaveRequestViewModel>> GetAllRequestsAsync(string userId);
        Task<LeaveRequestCreateViewModel> GetCreateLeaveRequestAsync();
        Task<IEnumerable<LeaveRequestViewModel>> GetAllPendingRequestsAsync();
        Task<LeaveRequestDetailsViewModel> GetByIdAsync(int id);
        Task<IEnumerable<CurrentlyOnLeaveViewModel>> GetCurrentlyOnLeaveAsync(DateTime date);
        Task CreateLeaveRequestAsync(LeaveRequestCreateViewModel model, string employeeId);
        Task EditLeaveRequestAsync(int id, LeaveRequestCreateViewModel model);
        Task ApproveAsync(int leaveRequestId, string approverId, string? hrComment);
        Task RejectAsync(int leaveRequestId, string approverId, string? hrComment);
        Task CancelAsync(int leaveRequestId, string userId);
        Task<IEnumerable<LeaveRequestHrListItemViewModel>> GetPendingForHrAsync(LeaveRequestPendingFilterViewModel filter);
    }
}
