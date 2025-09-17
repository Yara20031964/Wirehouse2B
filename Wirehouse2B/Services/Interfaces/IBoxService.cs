using Wirehouse2B.Domain.Entities;

namespace Wirehouse2B.Services.Interfaces
{
    public interface IBoxService
    {
        Task<IEnumerable<Transfer>> GetReadyForBoxing(int warehouseId);
        Task<Box> CreateBoxAsync(int transferId);
        Task AssignItemsToBox(int boxId, List<int> itemIds);
        Task ConfirmBoxed(int transferId);
    }
}
