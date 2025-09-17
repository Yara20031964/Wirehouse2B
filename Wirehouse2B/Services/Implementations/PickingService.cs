using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Domain.Enums;
using Wirehouse2B.Repositories.Implementations;
using Wirehouse2B.Repositories.Interfaces;
using Wirehouse2B.Services.Interfaces;

namespace Wirehouse2B.Services.Implementations
{
    public class PickingService : IPickingService
    {
        private readonly IPickingRepository _repository;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly ITransferRepository _transferRepository;
        public PickingService(IPickingRepository repository, IWarehouseRepository warehouseRepository, ITransferRepository transferRepository)
        {
            _repository = repository;
            _warehouseRepository = warehouseRepository;
            _transferRepository = transferRepository;
        }
        public async Task<IEnumerable<Picking>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Picking> CreatePickingAsync(Picking picking)
        {
            //cheaking the validation of warhouse id befor creation
            var wh = await _warehouseRepository.GetByIdAsync(picking.warehouseId);
            if (wh == null)
                throw new InvalidOperationException($"Warehouse with id {picking.warehouseId} not found.");

            var createdPicking = await _repository.AddAsync(picking);

            // After picking we make transfer status on hold and add mok data to list
            var transfer = new Transfer
            {
                pickingId = createdPicking.Id,
                WarehouseId = createdPicking.warehouseId,
                status = TransferStatus.OnHold,
                Items = new List<Item>
                {
                    new Item { Name = "Laptop Dell", quantityReq = 5, quantityScanned = 0, barcode = "111" },
                    new Item { Name = "Mouse Logitech", quantityReq = 2, quantityScanned = 0, barcode = "222" },
                    new Item { Name = "Keyboard HP", quantityReq = 3, quantityScanned = 0, barcode = "333" }
                }
            };

            picking.status = PickingStatus.Created;
            await _transferRepository.AddAsync(transfer);
            return createdPicking;
        }

        public async Task<bool> ConfirmSortedAsync(int pickingId)
        {
            var picking = await _repository.GetByIdAsync(pickingId);

            if (picking == null)
                throw new InvalidOperationException($"Picking with id {pickingId} not found.");

            if (picking.Transfer != null && picking.Transfer.status == TransferStatus.Verified)
            {
                picking.status = PickingStatus.Sorted;
                await _repository.UpdateAsync(picking);
                return true;
            }

            return false; 
        }
        public async Task MarkAsBoxed(int pickingId)
        {
            var picking = await _repository.GetByIdAsync(pickingId);
            if (picking == null)
                throw new Exception($"Picking with Id {pickingId} not found.");

            picking.status = PickingStatus.Boxed;
            await _repository.UpdateAsync(picking);
        }



    }
}
