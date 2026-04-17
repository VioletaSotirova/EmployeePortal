using EmployeePortal.Data.Models;

namespace EmployeePortal.Data.Repositories.Interfaces
{
    public interface IBonusTypeRepository
    {
        Task<IReadOnlyList<BonusType>> GetActiveAsync();
        Task<BonusType?> GetByIdAsync(int id);
        Task AddAsync(BonusType bonusType);
        Task<bool> ExistsByNameAsync(string name);
        Task SaveChangesAsync();
    }
}
