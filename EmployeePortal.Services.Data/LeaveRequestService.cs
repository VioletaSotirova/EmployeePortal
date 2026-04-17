using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels;
using Microsoft.Extensions.Logging;

namespace EmployeePortal.Services.Data
{
    public class LeaveRequestService : ILeaveRequestService
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly ILeaveSummaryService _leaveSummaryService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<LeaveRequestService> _logger;

        public LeaveRequestService(
            ILeaveRequestRepository leaveRequestRepository,
            ILeaveTypeRepository leaveTypeRepository,
            ILeaveSummaryService leaveSummaryService,
            INotificationService notificationService,
            ILogger<LeaveRequestService> logger)
        {
            _leaveRequestRepository = leaveRequestRepository;
            _leaveTypeRepository = leaveTypeRepository;
            _leaveSummaryService = leaveSummaryService;
            _notificationService = notificationService;
            _logger = logger;
        }

        /// <summary>HR/Admin approves a pending request: ensures summary for year/type, checks available days, increments UsedDays, marks as Approved.</summary>
        public async Task ApproveAsync(int leaveRequestId, string approverId, string? hrComment)
        {
            if (leaveRequestId <= 0)
            {
                throw new ArgumentException("Invalid leave request ID.", nameof(leaveRequestId));
            }

            if (string.IsNullOrWhiteSpace(approverId))
            {
                throw new ArgumentNullException(nameof(approverId));
            }

            var leaveRequest = await _leaveRequestRepository.GetForProcessingAsync(leaveRequestId);

            if (leaveRequest == null)
            {
                throw new InvalidOperationException("Leave request not found.");
            }

            if (leaveRequest.Status != LeaveRequestStatus.Pending)
            {
                throw new InvalidOperationException("Only pending requests can be approved.");
            }

            var employee = leaveRequest.Employee
                          ?? throw new InvalidOperationException("The employee does not exist.");

            var year = leaveRequest.StartDate.Year;

            var summary = await _leaveSummaryService.EnsureSummaryForUserYearAndTypeAsync(
                employee.Id, year, leaveRequest.LeaveTypeId);

            var availableDays = summary.TotalDays - summary.UsedDays;
            if (availableDays < leaveRequest.TotalDays)
            {
                throw new InvalidOperationException("Not enough leave days.");
            }

            summary.UsedDays += leaveRequest.TotalDays;

            leaveRequest.Status = LeaveRequestStatus.Approved;
            leaveRequest.ReviewedByHrId = approverId;
            leaveRequest.HrComment = hrComment;

            await _leaveRequestRepository.SaveChangesAsync();

            await TryNotifyLeaveDecisionAsync(
                leaveRequest.EmployeeId,
                leaveRequest,
                NotificationType.LeaveRequestApproved,
                "Leave request approved",
                hrComment,
                approverId);
        }

        /// <summary>Employee cancels their own Pending or Approved request; if Approved, decrements UsedDays in the summary for that year/type.</summary>
        public async Task CancelAsync(int leaveRequestId, string userId)
        {
            if (leaveRequestId <= 0)
            {
                throw new ArgumentException("Invalid leave request ID.", nameof(leaveRequestId));
            }

            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentNullException(nameof(userId));
            }

            var leaveRequest = await _leaveRequestRepository.GetForProcessingAsync(leaveRequestId);

            if (leaveRequest == null)
            {
                throw new InvalidOperationException("Leave request not found.");
            }

            if (leaveRequest.Status != LeaveRequestStatus.Pending &&
                leaveRequest.Status != LeaveRequestStatus.Approved)
            {
                throw new InvalidOperationException("Only pending or approved requests can be cancelled.");
            }

            if (leaveRequest.EmployeeId != userId)
            {
                throw new UnauthorizedAccessException("You cannot cancel this request.");
            }

            if (leaveRequest.Status == LeaveRequestStatus.Approved)
            {
                var employee = leaveRequest.Employee
                              ?? throw new InvalidOperationException("The employee does not exist.");

                var year = leaveRequest.StartDate.Year;

                var summary = employee.LeaveSummaries
                    .FirstOrDefault(x => x.LeaveTypeId == leaveRequest.LeaveTypeId && x.Year == year)
                    ?? throw new InvalidOperationException("Leave summary not found.");

                summary.UsedDays -= leaveRequest.TotalDays;

                if (summary.UsedDays < 0)
                {
                    summary.UsedDays = 0;
                }
            }

            leaveRequest.Status = LeaveRequestStatus.Cancelled;

            await _leaveRequestRepository.SaveChangesAsync();
        }

        /// <summary>Provides data for the "New request" form: list of leave types plus default start/end date (today). Used by GET Create and for HR leave-type dropdown.</summary>
        public async Task<LeaveRequestCreateViewModel> GetCreateLeaveRequestAsync()
        {
            var leaveTypes = await _leaveTypeRepository.GetAllLeaveTypesAsync();

            var leaveTypeViewModels = leaveTypes.Select(lt => new LeaveTypeDropdownViewModel
            {
                Id = lt.Id,
                Name = lt.Name
            })
                .ToList();

            var viewModel = new LeaveRequestCreateViewModel
            {
                LeaveTypes = leaveTypeViewModels,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today
            };

            return viewModel;
        }

        /// <summary>All requests for one employee (all statuses), ordered by created date. Used for "My requests" screen (LeaveRequest/Index).</summary>
        public async Task<IEnumerable<LeaveRequestViewModel>> GetAllRequestsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));
            }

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
            })
                .OrderByDescending(lr => lr.CreatedOn)
                .ToList();

            return leaveRequestViewModels;
        }

        /// <summary>HR/Admin rejects a pending request: sets status to Rejected and stores HR comment.</summary>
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

            var leaveRequest = await _leaveRequestRepository.GetForProcessingAsync(leaveRequestId);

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

            await _leaveRequestRepository.SaveChangesAsync();

            await TryNotifyLeaveDecisionAsync(
                leaveRequest.EmployeeId,
                leaveRequest,
                NotificationType.LeaveRequestRejected,
                "Leave request rejected",
                hrComment,
                approverId);
        }

        /// <summary>Employee views their own request details; returns null if not found or not owned.</summary>
        public async Task<LeaveRequestDetailsViewModel?> GetDetailsForEmployeeAsync(int id, string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new ArgumentException("User ID cannot be null or empty.", nameof(employeeId));
            }

            var leaveRequest = await _leaveRequestRepository.GetByIdWithDetailsAsync(id);
            if (leaveRequest == null || leaveRequest.EmployeeId != employeeId)
            {
                return null;
            }

            return new LeaveRequestDetailsViewModel
            {
                Id = leaveRequest.Id,
                EmployeeName = leaveRequest.Employee.FirstName + " " + leaveRequest.Employee.LastName,
                LeaveTypeName = leaveRequest.LeaveType.Name,
                StartDate = leaveRequest.StartDate,
                EndDate = leaveRequest.EndDate,
                TotalDays = leaveRequest.TotalDays,
                Status = leaveRequest.Status.ToString(),
                CreatedOn = leaveRequest.CreatedOn,
                HrComment = leaveRequest.HrComment
            };
        }

        /// <summary>Loads the edit form for a pending request belonging to the employee only.</summary>
        public async Task<LeaveRequestCreateViewModel?> GetEditLeaveRequestAsync(int id, string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new ArgumentException("User ID cannot be null or empty.", nameof(employeeId));
            }

            var leaveRequest = await _leaveRequestRepository.GetByIdWithDetailsAsync(id);
            if (leaveRequest == null || leaveRequest.EmployeeId != employeeId || leaveRequest.Status != LeaveRequestStatus.Pending)
            {
                return null;
            }

            var vm = await GetCreateLeaveRequestAsync();
            vm.SelectedLeaveTypeId = leaveRequest.LeaveTypeId;
            vm.StartDate = leaveRequest.StartDate;
            vm.EndDate = leaveRequest.EndDate;
            return vm;
        }

        /// <summary>Employee edits a pending request: checks overlap and available days for year/type; updates dates, days and leave type.</summary>
        public async Task EditLeaveRequestAsync(int id, LeaveRequestCreateViewModel model, string employeeId)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            if (id <= 0)
            {
                throw new ArgumentException("Invalid request id.");
            }

            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new ArgumentException("Invalid employee.", nameof(employeeId));
            }

            if (model.StartDate < DateTime.Today)
            {
                throw new InvalidOperationException("Start date cannot be in the past.");
            }

            if (model.EndDate < model.StartDate)
            {
                throw new InvalidOperationException("End date cannot be earlier than start date.");
            }

            var leaveRequest = await _leaveRequestRepository
                .GetForProcessingAsync(id);

            if (leaveRequest == null)
            {
                throw new InvalidOperationException("Leave request not found.");
            }

            if (leaveRequest.EmployeeId != employeeId)
            {
                throw new UnauthorizedAccessException("You cannot edit this request.");
            }

            if (leaveRequest.Status != LeaveRequestStatus.Pending)
            {
                throw new InvalidOperationException("Only pending requests can be edited.");
            }

            var hasOverlap = await _leaveRequestRepository
                .HasOverlappingRequestAsync(
                    leaveRequest.EmployeeId,
                    model.StartDate,
                    model.EndDate,
                    id);

            if (hasOverlap)
            {
                throw new InvalidOperationException("You already have another leave request in this period.");
            }

            var totalDays = (model.EndDate - model.StartDate).Days + 1;

            var leaveType = await _leaveTypeRepository
                .GetLeaveTypeByIdAsync(model.SelectedLeaveTypeId);

            var leaveRequests = await _leaveRequestRepository
                .GetByEmployeeIdAsync(leaveRequest.EmployeeId);

            var approvedDays = leaveRequests
                .Where(lr =>
                    lr.Id != id &&
                    lr.Status == LeaveRequestStatus.Approved &&
                    lr.LeaveTypeId == model.SelectedLeaveTypeId &&
                    lr.StartDate.Year == model.StartDate.Year)
                .Sum(lr => lr.TotalDays);

            if (leaveType.DefaultDaysPerYear - approvedDays < totalDays)
            {
                throw new InvalidOperationException("Not enough available leave days.");
            }

            leaveRequest.StartDate = model.StartDate;
            leaveRequest.EndDate = model.EndDate;
            leaveRequest.TotalDays = totalDays;
            leaveRequest.LeaveTypeId = model.SelectedLeaveTypeId;

            await _leaveRequestRepository.UpdateAsync(leaveRequest);
            await _leaveRequestRepository.SaveChangesAsync();
        }

        /// <summary>Creates a new request by employee: validates dates, overlap and available days for year/type; creates record with Pending status.</summary>
        public async Task CreateLeaveRequestAsync(LeaveRequestCreateViewModel model, string employeeId)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            if (string.IsNullOrWhiteSpace(employeeId))
            {
                throw new ArgumentException("Invalid employee.");
            }

            if (model.StartDate < DateTime.Today)
            {
                throw new InvalidOperationException("Start date cannot be in the past.");
            }

            if (model.EndDate < model.StartDate)
            {
                throw new InvalidOperationException("End date cannot be earlier than start date.");
            }

            var leaveType = await _leaveTypeRepository
                .GetLeaveTypeByIdAsync(model.SelectedLeaveTypeId);

            if (leaveType == null)
            {
                throw new InvalidOperationException("Invalid leave type.");
            }

            var hasOverlap = await _leaveRequestRepository
                .HasOverlappingRequestAsync(
                    employeeId,
                    model.StartDate,
                    model.EndDate);

            if (hasOverlap)
            {
                throw new InvalidOperationException("You already have a leave request in this period.");
            }

            var totalDays = (model.EndDate - model.StartDate).Days + 1;

            var leaveRequests = await _leaveRequestRepository
                .GetByEmployeeIdAsync(employeeId);

            var approvedRequestsForYear = leaveRequests
                .Where(lr =>
                    lr.Status == LeaveRequestStatus.Approved &&
                    lr.LeaveTypeId == model.SelectedLeaveTypeId &&
                    lr.StartDate.Year == model.StartDate.Year)
                .Sum(lr => lr.TotalDays);

            if (leaveType.DefaultDaysPerYear - approvedRequestsForYear < totalDays)
            {
                throw new InvalidOperationException("Not enough available leave days.");
            }

            var leaveRequest = new LeaveRequest
            {
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                TotalDays = totalDays,
                EmployeeId = employeeId,
                LeaveTypeId = model.SelectedLeaveTypeId,
                Status = LeaveRequestStatus.Pending,
                CreatedOn = DateTime.Now
            };

            await _leaveRequestRepository.AddAsync(leaveRequest);
            await _leaveRequestRepository.SaveChangesAsync();
        }

        /// <summary>All requests with Pending status (no filter). Used for HR dashboard count and "latest N" list, not for the filtered Pending page.</summary>
        public async Task<IEnumerable<LeaveRequestViewModel>> GetAllPendingRequestsAsync()
        {
            var pendingRequests = await _leaveRequestRepository.GetAllAsync();

            var pendingRequestViewModels = pendingRequests
                .Where(lr => lr.Status == LeaveRequestStatus.Pending)
                .Select(lr => new LeaveRequestViewModel
                {
                    Id = lr.Id,
                    LeaveTypeName = lr.LeaveType.Name,
                    StartDate = lr.StartDate,
                    EndDate = lr.EndDate,
                    TotalDays = lr.TotalDays,
                    Status = lr.Status.ToString(),
                    CreatedOn = lr.CreatedOn
                })
                .OrderByDescending(lr => lr.CreatedOn)
                .ToList();

            return pendingRequestViewModels;
        }

        /// <summary>Single request by Id for the "Request details" screen (HR Details): employee name, type, period, days, status, HR comment.</summary>
        public async Task<LeaveRequestDetailsViewModel> GetByIdAsync(int id)
        {
            var leaveRequest = await _leaveRequestRepository
                .GetByIdWithDetailsAsync(id);

            if (leaveRequest == null)
            {
                throw new InvalidOperationException("Leave request not found.");
            }

            return new LeaveRequestDetailsViewModel
            {
                Id = leaveRequest.Id,
                EmployeeName = leaveRequest.Employee.FirstName + " " + leaveRequest.Employee.LastName,
                LeaveTypeName = leaveRequest.LeaveType.Name,
                StartDate = leaveRequest.StartDate,
                EndDate = leaveRequest.EndDate,
                TotalDays = leaveRequest.TotalDays,
                Status = leaveRequest.Status.ToString(),
                CreatedOn = leaveRequest.CreatedOn,
                HrComment = leaveRequest.HrComment
            };
        }

        /// <summary>List of employees on leave on a given date: only Approved requests where the date falls between StartDate and EndDate. Used for HR "Currently on leave" and dashboard count.</summary>
        public async Task<IEnumerable<CurrentlyOnLeaveViewModel>> GetCurrentlyOnLeaveAsync(DateTime date)
        {
            var allRequests = await _leaveRequestRepository.GetAllAsync();

            var currentlyOnLeave = allRequests
                .Where(lr => lr.Status == LeaveRequestStatus.Approved &&
                             lr.StartDate <= date &&
                             lr.EndDate >= date)
                .Select(lr => new CurrentlyOnLeaveViewModel
                {
                    EmployeeName = lr.Employee.FirstName + " " + lr.Employee.LastName,
                    LeaveTypeName = lr.LeaveType.Name,
                    StartDate = lr.StartDate,
                    EndDate = lr.EndDate
                })
                .OrderBy(x => x.EmployeeName)
                .ToList();

            return currentlyOnLeave;
        }

        /// <summary>Filtered list for HR "Pending requests" screen: by employee name, leave type, from/to date; returns only Pending. Used by Pending action with filter form.</summary>
        public async Task<IEnumerable<LeaveRequestHrListItemViewModel>> GetPendingForHrAsync(LeaveRequestPendingFilterViewModel filter)
        {
            var all = await _leaveRequestRepository.GetAllAsync();
            var query = all
                .Where(lr => lr.Status == LeaveRequestStatus.Pending)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(filter.EmployeeName))
            {
                var term = filter.EmployeeName.Trim().ToLower();
                query = query.Where(lr =>
                    (lr.Employee.FirstName + " " + lr.Employee.LastName).ToLower().Contains(term));
            }
            if (filter.LeaveTypeId.HasValue)
            {
                query = query.Where(lr => lr.LeaveTypeId == filter.LeaveTypeId.Value);
            }
            if (filter.FromDate.HasValue)
            {
                query = query.Where(lr => lr.StartDate.Date >= filter.FromDate.Value.Date);
            }
            if (filter.ToDate.HasValue)
            {
                query = query.Where(lr => lr.EndDate.Date <= filter.ToDate.Value.Date);
            }
            return query
                .OrderByDescending(lr => lr.CreatedOn)
                .Select(lr => new LeaveRequestHrListItemViewModel
                {
                    Id = lr.Id,
                    EmployeeName = lr.Employee.FirstName + " " + lr.Employee.LastName,
                    LeaveTypeName = lr.LeaveType.Name,
                    StartDate = lr.StartDate,
                    EndDate = lr.EndDate,
                    TotalDays = lr.TotalDays,
                    CreatedOn = lr.CreatedOn
                })
                .ToList();
        }

        private async Task TryNotifyLeaveDecisionAsync(
            string employeeId,
            LeaveRequest leaveRequest,
            NotificationType type,
            string title,
            string? hrComment,
            string? senderId)
        {
            try
            {
                var message = BuildLeaveDecisionNotificationMessage(leaveRequest, hrComment);
                await _notificationService.CreateAsync(employeeId, title, message, type, senderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to create leave decision notification for employee {EmployeeId}, leave request {LeaveRequestId}.",
                    employeeId,
                    leaveRequest.Id);
            }
        }

        private static string BuildLeaveDecisionNotificationMessage(LeaveRequest leaveRequest, string? hrComment)
        {
            var typeName = leaveRequest.LeaveType?.Name ?? "Leave";
            var text = $"{typeName}: {leaveRequest.StartDate:dd.MM.yyyy} - {leaveRequest.EndDate:dd.MM.yyyy} ({leaveRequest.TotalDays} days).";

            if (!string.IsNullOrWhiteSpace(hrComment))
            {
                text += " Comment: " + hrComment.Trim();
            }

            if (text.Length > 500)
            {
                text = text[..497] + "...";
            }

            return text;
        }
    }
}
