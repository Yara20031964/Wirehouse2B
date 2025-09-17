using Microsoft.EntityFrameworkCore;
using Wirehouse2B.Data;
using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Repositories.Interfaces;

namespace Wirehouse2B.Repositories.Implementations
{
    public class PickingRepository : IPickingRepository
    {
        private readonly AppDbContext _appDbContext;

        public PickingRepository (AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<Picking>> GetAllAsync()
        {
            return await _appDbContext.Pickings.ToListAsync();
        }
        public async Task<Picking> AddAsync(Picking picking)
        {
            await _appDbContext.Pickings.AddAsync(picking);
            await _appDbContext.SaveChangesAsync();
            return picking;
        }

        public async Task<Picking?> GetByIdAsync(int id)
        {
            return await _appDbContext.Pickings
                .Include(p => p.Transfer)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task UpdateAsync(Picking picking)
        {
            _appDbContext.Pickings.Update(picking);
            await _appDbContext.SaveChangesAsync();
        }

    }
}
