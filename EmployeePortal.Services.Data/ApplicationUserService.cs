using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using EmployeePortal.Services.Data.Interfaces;

namespace EmployeePortal.Services.Data
{
    public class ApplicationUserService : IApplicationUserService
    {
        private readonly IApplicationUserRepository _userRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;

        public ApplicationUserService(IApplicationUserRepository userRepository, ILeaveTypeRepository leaveTypeRepository)
        {
            this._userRepository = userRepository;
            this._leaveTypeRepository = leaveTypeRepository;
        }

    }
}
