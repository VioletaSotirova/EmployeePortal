using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Data.Repositories
{
    public class BonusTypeRepository : IBonusTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public BonusTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<BonusType>> GetActiveAsync()
        {
            return await _context.BonusTypes
                .AsNoTracking()
                .Where(bt => bt.IsActive)
                .OrderBy(bt => bt.Name)
                .ToListAsync();
        }

        public async Task<BonusType?> GetByIdAsync(int id)
        {
            return await _context.BonusTypes.FirstOrDefaultAsync(bt => bt.Id == id);
        }

        public async Task AddAsync(BonusType bonusType)
        {
            await _context.BonusTypes.AddAsync(bonusType);
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.BonusTypes.AnyAsync(bt => bt.Name == name);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
