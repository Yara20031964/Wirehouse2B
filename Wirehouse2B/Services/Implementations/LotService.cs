using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Domain.Enums;
using Wirehouse2B.Repositories.Interfaces;
using Wirehouse2B.Services.Interfaces;

namespace Wirehouse2B.Services.Implementations
{
    public class LotService : ILotService
    {
        private readonly ILotRepository _lotRepo;
        private readonly IBoxRepository _boxRepo;

        public LotService(ILotRepository lotRepo, IBoxRepository boxRepo)
        {
            _lotRepo = lotRepo;
            _boxRepo = boxRepo;
        }
        public async Task<IEnumerable<Lot>> GetAllAsync()
        {
            return await _lotRepo.GetAllAsync();
        }
        public async Task AssignBoxToLot(int boxId, int lotId)
        {
            var box = await _boxRepo.GetByIdAsync(boxId);
            if (box == null) throw new Exception("Box not found.");

            var lot = await _lotRepo.GetByIdAsync(lotId);
            if (lot == null) throw new Exception("Lot not found.");

            box.LotId = lotId;
            lot.Boxes.Add(box);

            await _boxRepo.UpdateAsync(box);
            await _lotRepo.UpdateAsync(lot);
        }

        public async Task ConfirmLots(List<int> lotIds)
        {
            if (lotIds == null || !lotIds.Any())
                throw new Exception("No lots selected.");

            foreach (var lotId in lotIds)
            {
                var lot = await _lotRepo.GetByIdAsync(lotId);
                if (lot == null) throw new Exception($"Lot with Id {lotId} not found.");

                lot.status = LotStatus.Ready;
                await _lotRepo.UpdateAsync(lot);
            }

        }

        public async Task AutoAssignBoxesToLots(int warehouseId)
        {
            // Get all Transfers that are Boxed, including Boxes
            var transfers = await _boxRepo.GetTransfersByPickingStatusAsync(warehouseId, PickingStatus.Boxed);

            foreach (var transfer in transfers)
            {
                foreach (var box in transfer.Boxes)
                {
                    if (box.LotId == null)
                    {
                        // Create new Lot
                        var lot = new Lot { status = LotStatus.Ready };
                        await _lotRepo.AddAsync(lot); // Id now guaranteed by SaveChanges

                        // Assign box to lot
                        box.LotId = lot.Id;

                        // Update the box in DB
                        await _boxRepo.UpdateAsync(box);

                        // Optional: add box to lot's collection (only needed if you plan to use lot.Boxes in memory)
                        lot.Boxes.Add(box);

                        // Update lot in DB
                        await _lotRepo.UpdateAsync(lot);
                    }
                }
            }
        }



    }

}
