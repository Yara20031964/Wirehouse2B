using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Domain.Enums;

namespace Wirehouse2B.Repositories.Interfaces
{
    public interface IBoxRepository
    {
        Task<Box?> GetByIdAsync(int boxId);
        Task<Box> AddAsync(Box box);
        Task UpdateAsync(Box box);
        Task<Transfer?> GetTransferWithItemsAsync(int transferId);
        Task<IEnumerable<Transfer>> GetTransfersByPickingStatusAsync(int warehouseId, PickingStatus status);
    }
}

