
using EmployeePortal.Web.ViewModels;

namespace EmployeePortal.Services.Data.Interfaces
{
    public interface ILeaveRequestService
    {
        Task<IEnumerable<LeaveRequestViewModel>> GetAllRequestsAsync(string userId);
        Task<LeaveRequestCreateViewModel> GetCreateLeaveRequestAsync();
        Task CreateLeaveRequestAsync(LeaveRequestCreateViewModel model, string employeeId);
        Task EditLeaveRequestAsync(int id, LeaveRequestCreateViewModel model);
        Task DeleteLeaveRequestAsync(int id);     
        Task ApproveAsync(int leaveRequestId, string approverId, string? hrComment);
        Task RejectAsync(int leaveRequestId, string approverId, string? hrComment);
        Task CancelAsync(int leaveRequestId, string userId);




    }
}
