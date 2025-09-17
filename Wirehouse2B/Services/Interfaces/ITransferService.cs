using Wirehouse2B.Domain.Entities;

namespace Wirehouse2B.Services.Interfaces
{
    public interface ITransferService
    {
        Task<IEnumerable<Transfer>> GetOnHoldByWarehouseAsync(int warehouseId);
        Task<IEnumerable<Item>> GetItemsByTransfersAsync(IEnumerable<int> transferIds);
        Task<Item?> VerifyItemScanAsync(int transferId, string barcode);
    }
}
