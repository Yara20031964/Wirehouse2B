using Microsoft.EntityFrameworkCore;
using Wirehouse2B.Data;
using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Domain.Enums;
using Wirehouse2B.Repositories.Interfaces;

namespace Wirehouse2B.Repositories.Implementations
{
    public class TransferRepository : ITransferRepository
    {
        private readonly AppDbContext _appDbContext;

        public TransferRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<Transfer> AddAsync(Transfer transfer)
        {
            await _appDbContext.Transfers.AddAsync(transfer);
            await _appDbContext.SaveChangesAsync();
            return transfer;
        }
        public async Task<IEnumerable<Transfer>> GetOnHoldByWarehouseAsync(int warehouseId)
        {
            return await _appDbContext.Transfers
                .Where(t => t.WarehouseId == warehouseId && t.status == TransferStatus.OnHold).Include(t => t.Items)
                .ToListAsync();
        }

        public async Task<Transfer?> GetByIdAsync(int id)
        {
            //Note why we use include? that was as inner join to get all item that was related to this transfer 
            return await _appDbContext.Transfers
                .Include(t => t.Items)
                .FirstOrDefaultAsync(t => t.id == id);
        }

        public async Task UpdateAsync(Transfer transfer)
        {
            _appDbContext.Transfers.Update(transfer);
            await _appDbContext.SaveChangesAsync();
        }
    }
}
