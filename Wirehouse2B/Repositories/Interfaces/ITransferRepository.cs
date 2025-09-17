using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Domain.Enums;

namespace Wirehouse2B.Repositories.Interfaces
{
    public interface ITransferRepository
    {
        Task<Transfer> AddAsync(Transfer transfer);
        Task<IEnumerable<Transfer>> GetOnHoldByWarehouseAsync(int warehouseId);

        //to use it in service ti get transfer id to check if all item verified to change status to verified
        Task<Transfer?> GetByIdAsync(int id);
        //after we change status we need to save it on database

        Task UpdateAsync(Transfer transfer);
    }
}
