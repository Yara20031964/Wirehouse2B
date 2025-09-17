using Microsoft.EntityFrameworkCore;
using Wirehouse2B.Data;
using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Domain.Enums;
using Wirehouse2B.Repositories.Interfaces;

namespace Wirehouse2B.Repositories.Implementations
{
    public class BoxRepository : IBoxRepository
    {
        private readonly AppDbContext _context;
        public BoxRepository(AppDbContext context) => _context = context;

        public async Task<Box?> GetByIdAsync(int boxId)
        {
            return await _context.Set<Box>()
                .Include(b => b.Items)
                .FirstOrDefaultAsync(b => b.id == boxId);
        }

        public async Task<Box> AddAsync(Box box)
        {
            await _context.Set<Box>().AddAsync(box);
            await _context.SaveChangesAsync();
            return box;
        }

        public async Task UpdateAsync(Box box)
        {
            _context.Set<Box>().Update(box);
            await _context.SaveChangesAsync();
        }

        public async Task<Transfer?> GetTransferWithItemsAsync(int transferId)
        {
            return await _context.Transfers
                .Include(t => t.Items)
                .Include(t => t.Boxes)
                .FirstOrDefaultAsync(t => t.id == transferId);
        }

        public async Task<IEnumerable<Transfer>> GetTransfersByPickingStatusAsync(int warehouseId, PickingStatus status)
        {
            return await _context.Transfers
                .Include(t=>t.Items)
                .Include(t => t.picking)
                .Include(t=>t.Boxes)
                .Where(t => t.WarehouseId == warehouseId && t.picking != null && t.picking.status == status)
                .ToListAsync();
        }
    }
}
