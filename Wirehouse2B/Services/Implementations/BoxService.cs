using System.Security.Cryptography.Xml;
using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Domain.Enums;
using Wirehouse2B.Repositories.Implementations;
using Wirehouse2B.Repositories.Interfaces;
using Wirehouse2B.Services.Interfaces;

namespace Wirehouse2B.Services.Implementations
{
    public class BoxService : IBoxService
    {
        private readonly IBoxRepository _boxRepo;
        private readonly IItemRepository _itemRepo;
        private readonly IPickingRepository _pickingRepository;
        private readonly IPickingService _pickingService;

        public BoxService(IBoxRepository boxRepo, IItemRepository itemRepo, IPickingService pickingService)
        {
            _boxRepo = boxRepo;
            _itemRepo = itemRepo;
            _pickingService = pickingService;
        }

        public async Task<IEnumerable<Transfer>> GetReadyForBoxing(int warehouseId)
        {
            return await _boxRepo.GetTransfersByPickingStatusAsync(warehouseId, PickingStatus.Sorted);
        }
        public async Task<Box> CreateBoxAsync(int transferId)
        {
            var transfer = await _boxRepo.GetTransferWithItemsAsync(transferId);
            if(transfer == null)
                throw new Exception("Transfer not found.");
            if (transfer.picking.status != PickingStatus.Sorted)
                throw new Exception("Cannot create box: Transfer Picking is not Sorted.");

            var box = new Box { transferId = transferId };
            //hna hy7sal create haytdaf fi al database auto id and transfer id
            return await _boxRepo.AddAsync(box);
        }

        public async Task AssignItemsToBox(int boxId, List<int> itemIds)
        {
            var box = await _boxRepo.GetByIdAsync(boxId);
            if (box == null) throw new Exception("Box not found.");
            var transfer = await _boxRepo.GetTransferWithItemsAsync(box.transferId);
            if (transfer == null)
                throw new Exception("Transfer not found.");
            foreach (var itemId in itemIds)
            {
                var item = transfer.Items.FirstOrDefault(i => i.Id == itemId);
                if (item == null)
                    throw new Exception($"Item {itemId} does not belong to this transfer.");

                //To make sure that this item not found in any box
                if (transfer.Boxes.Any(b => b.Items.Contains(item)))
                    throw new Exception($"Item {itemId} is already assigned to another box.");
                box.Items.Add(item);

            }
            await _boxRepo.UpdateAsync(box);

        }
        public async Task ConfirmBoxed(int transferId)
        {
            var transfer = await _boxRepo.GetTransferWithItemsAsync(transferId);
            if (transfer == null) throw new Exception("Transfer not found.");
            //Check if this all item are assign to any box
            if (transfer.Items.Any(i => !transfer.Boxes.Any(b => b.Items.Contains(i))))
                throw new Exception("Not all items are boxed.");
            await _pickingService.MarkAsBoxed(transfer.pickingId);

        }



    }
}
