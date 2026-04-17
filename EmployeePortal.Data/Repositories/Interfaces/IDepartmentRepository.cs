using EmployeePortal.Data.Models;

namespace EmployeePortal.Data.Repositories.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<IReadOnlyList<Department>> GetActiveAsync();
    }
}
