using Microsoft.EntityFrameworkCore;
using Wirehouse2B.Data;
using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Repositories.Interfaces;

namespace Wirehouse2B.Repositories.Implementations
{
    public class LotRepository : ILotRepository
    {
        private readonly AppDbContext _context;
        public LotRepository(AppDbContext context) => _context = context;

        public async Task<Lot> AddAsync(Lot lot)
        {
            await _context.Lots.AddAsync(lot);
            await _context.SaveChangesAsync();
            return lot;
        }

        public async Task<Lot?> GetByIdAsync(int id)
        {
            return await _context.Lots
                .Include(l => l.Boxes)
                .ThenInclude(b => b.Items)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task UpdateAsync(Lot lot)
        {
            _context.Lots.Update(lot);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Lot>> GetAllAsync()
        {
            return await _context.Lots.Include(l => l.Boxes)
                                      .ThenInclude(b => b.Items)
                                      .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }



    }
}
