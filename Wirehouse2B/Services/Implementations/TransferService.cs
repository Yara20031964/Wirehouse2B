using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Domain.Enums;
using Wirehouse2B.Repositories.Interfaces;
using Wirehouse2B.Services.Interfaces;

namespace Wirehouse2B.Services.Implementations
{
    public class TransferService : ITransferService
    {
        private readonly ITransferRepository _transferRepository;
        private readonly IItemRepository _itemRepository;

        public TransferService(ITransferRepository transferRepository, IItemRepository itemRepository)
        {
            _transferRepository = transferRepository;
            _itemRepository = itemRepository;
        }

        public async Task<IEnumerable<Transfer>> GetOnHoldByWarehouseAsync(int warehouseId)
        {
            return await _transferRepository.GetOnHoldByWarehouseAsync(warehouseId);
        }

        public async Task<IEnumerable<Item>> GetItemsByTransfersAsync(IEnumerable<int> transferIds)
        {
            return await _itemRepository.GetItemsByTransfersAsync(transferIds);
        }
        public async Task<Item?> VerifyItemScanAsync(int transferId, string barcode)
        {
            var item = await _itemRepository.VerifyItemScanAsync(transferId, barcode);

            if (item != null)
            {
                var transfer = await _transferRepository.GetByIdAsync(transferId);
                if (transfer != null)
                {
                    if (transfer.Items.All(i => i.quantityScanned == i.quantityReq))
                    {
                        transfer.status = TransferStatus.Verified;
                        await _transferRepository.UpdateAsync(transfer);
                    }
                }
            }

            return item;
        }
    }
}
