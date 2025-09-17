using Microsoft.EntityFrameworkCore;
using Wirehouse2B.Data;
using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Repositories.Interfaces;

namespace Wirehouse2B.Repositories.Implementations
{
    public class ItemRepository : IItemRepository
    {
        private readonly AppDbContext _context;

        public ItemRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Item>> GetItemsByTransfersAsync(IEnumerable<int> transferIds)
        {
            return await _context.Items
                .Where(i => transferIds.Contains(i.TransferId))
                .ToListAsync();
        }

        public async Task<Item?> VerifyItemScanAsync(int transferId, string barcode)
        {
            var item = await _context.Items
                .FirstOrDefaultAsync(i => i.TransferId == transferId && i.barcode == barcode);

            if (item != null && item.quantityScanned < item.quantityReq)
            {
                item.quantityScanned++;
                _context.Items.Update(item);
                await _context.SaveChangesAsync();
            }

            return item;
        }


    }
}
