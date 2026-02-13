using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels;
using Microsoft.Identity.Client;

namespace EmployeePortal.Services.Data
{
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;

        public LeaveRequestService(ILeaveRequestRepository leaveRequestRepository,
            ILeaveTypeRepository leaveTypeRepository)
        {
            this._leaveRequestRepository = leaveRequestRepository;
            this._leaveTypeRepository = leaveTypeRepository;
        }
        public async Task ApproveAsync(int leaveRequestId, string approverId, string? hrComment)
        {
            if (leaveRequestId < 0)
            {
                throw new ArgumentException("Invalid leave request ID.");
            }

            if (string.IsNullOrWhiteSpace(approverId))
                throw new ArgumentNullException(nameof(approverId));

            var leaveRequest = await _leaveRequestRepository.GetForApprovalAsync(leaveRequestId);

            if (leaveRequest == null)
            {
                throw new InvalidOperationException("Leave request not found.");
            }

            if (leaveRequest.Status != LeaveRequestStatus.Pending)
            {
                throw new InvalidOperationException("Only pending requests can be approved.");
            }

            leaveRequest.Status = LeaveRequestStatus.Approved;

            var employee = leaveRequest.Employee;

            if (employee == null)
            {
                throw new InvalidOperationException("The employee does not exist!");
            }

            var summary = employee.LeaveSummaries
                .FirstOrDefault(x => x.LeaveTypeId == leaveRequest.LeaveTypeId);

            if (summary == null)
            {
                throw new InvalidOperationException("Leave summary not found.");
            }

            if (summary.TotalDays - summary.UsedDays < leaveRequest.TotalDays)
            {
                throw new InvalidOperationException("Not enough leave days.");
            }

            summary.UsedDays += leaveRequest.TotalDays;

            leaveRequest.ReviewedByHrId = approverId;
            leaveRequest.HrComment = hrComment;

            await _leaveRequestRepository.UpdateAsync(leaveRequest);
            await _leaveRequestRepository.SaveChangesAsync();

        }

        public async Task CancelAsync(int leaveRequestId, string userId)
        {
            if (leaveRequestId <= 0)
                throw new ArgumentException("Invalid leave request ID.", nameof(leaveRequestId));

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentNullException(nameof(userId));

            var leaveRequest = await _leaveRequestRepository.GetForCancelAsync(leaveRequestId);

            if (leaveRequest == null)
                throw new InvalidOperationException("Leave request not found.");

            if (leaveRequest.Status != LeaveRequestStatus.Pending &&
                leaveRequest.Status != LeaveRequestStatus.Approved)
            {
                throw new InvalidOperationException("Only pending or approved requests can be cancelled.");
            }

            var employee = leaveRequest.Employee;

            if (employee == null)
                throw new InvalidOperationException("The employee does not exist!");

            var year = leaveRequest.StartDate.Year;

            var summary = employee.LeaveSummaries
                .FirstOrDefault(x => x.LeaveTypeId == leaveRequest.LeaveTypeId &&
                                     x.Year == year);

            if (summary == null)
                throw new InvalidOperationException("Leave summary not found.");

            if (leaveRequest.Status == LeaveRequestStatus.Approved)
            {
                summary.UsedDays -= leaveRequest.TotalDays;

                if (summary.UsedDays < 0)
                    summary.UsedDays = 0;
            }

            leaveRequest.Status = LeaveRequestStatus.Cancelled;

            await _leaveRequestRepository.SaveChangesAsync();
        }

        public async Task<LeaveRequestCreateViewModel> GetCreateLeaveRequestAsync()
        {
            var leaveTypes = await _leaveTypeRepository.GetAllLeaveTypesAsync();

            var leaveTypeViewModels = leaveTypes.Select(lt => new LeaveTypeDropdownViewModel
            {
                Id = lt.Id,
                Name = lt.Name
            }).ToList();

            var viewModel = new LeaveRequestCreateViewModel
            {
                LeaveTypes = leaveTypeViewModels,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today
            };

            return viewModel;
        }

        public async Task DeleteLeaveRequestAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid leave request ID.", nameof(id));
            }

            var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);

            if (leaveRequest == null)
            {
                throw new InvalidOperationException("There is no leave application with this ID.");
            }

            await _leaveRequestRepository.DeleteAsync(id);
            await _leaveRequestRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<LeaveRequestViewModel>> GetAllRequestsAsync(string userId)
        {

            var userLeaveRequests = await _leaveRequestRepository.GetByEmployeeIdAsync(userId);

            var leaveRequestViewModels = userLeaveRequests.Select(lr => new LeaveRequestViewModel
            {
                Id = lr.Id,
                LeaveTypeName = lr.LeaveType.Name,
                StartDate = lr.StartDate,
                EndDate = lr.EndDate,
                TotalDays = lr.TotalDays,
                Status = lr.Status.ToString(),
                CreatedOn = lr.CreatedOn
            }).ToList();

            return leaveRequestViewModels;
        }

        public async Task RejectAsync(int leaveRequestId, string approverId, string? hrComment)
        {
           if (leaveRequestId <= 0)
            {
                throw new ArgumentException(nameof(leaveRequestId));
            }

           if (approverId == null)
            {
                throw new ArgumentException(nameof(approverId));
            }

           var leaveRequest = await _leaveRequestRepository.GetForCancelAsync(leaveRequestId);

            if (leaveRequest == null)
            {
                throw new ArgumentException(nameof(leaveRequestId));
            }

            if (leaveRequest.Status != LeaveRequestStatus.Pending)
            {
                throw new InvalidOperationException("Only pending requests can be rejected.");
            }

            leaveRequest.Status = LeaveRequestStatus.Rejected;
            leaveRequest.ReviewedByHrId = approverId;
            leaveRequest.HrComment = hrComment;

            await _leaveRequestRepository.UpdateAsync(leaveRequest);
            await _leaveRequestRepository.SaveChangesAsync();

        }

        public Task EditLeaveRequestAsync(int id, LeaveRequestCreateViewModel model)
        {
            throw new NotImplementedException();
        }

        public async Task CreateLeaveRequestAsync(LeaveRequestCreateViewModel model, string employeeId)
        {
            if (model.StartDate < DateTime.Today)
            {
                throw new InvalidOperationException("Start date cannot be in the past.");
            }

            if (model.EndDate < model.StartDate)
            {
                throw new InvalidOperationException("End date cannot be earlier than start date.");
            }

            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new ArgumentException("Employee with this id does not exsist.");
            }

            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            var leaveType = await _leaveTypeRepository.GetLeaveTypeByIdAsync(model.SelectedLeaveTypeId);

            if (leaveType == null)
            {
                throw new InvalidOperationException("This leave type does not exsist.");
            }

            var leaveRequest = new LeaveRequest
            {
                EndDate = model.EndDate,
                StartDate = model.StartDate,
                EmployeeId = employeeId,
                Status = LeaveRequestStatus.Pending,
                CreatedOn = DateTime.Now,
                LeaveTypeId = model.SelectedLeaveTypeId,
                TotalDays = (model.EndDate - model.StartDate).Days + 1,
            };

            await _leaveRequestRepository.AddAsync(leaveRequest);
            await _leaveRequestRepository.SaveChangesAsync();
        }
    }
}
