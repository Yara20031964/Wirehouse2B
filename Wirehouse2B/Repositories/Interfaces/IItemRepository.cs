using Wirehouse2B.Domain.Entities;

namespace Wirehouse2B.Repositories.Interfaces
{
    public interface IItemRepository
    {
        //(we get list of item as require I want to scan items from the selected transfers,
        Task<IEnumerable<Item>> GetItemsByTransfersAsync(IEnumerable<int> transferIds);

        //we put question mark as this function can return obj or null
        Task<Item?> VerifyItemScanAsync(int TransferId, string barcode);
    }
}
