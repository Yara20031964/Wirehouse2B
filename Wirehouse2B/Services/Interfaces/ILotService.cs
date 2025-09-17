using Wirehouse2B.Domain.Entities;

namespace Wirehouse2B.Services.Interfaces
{
    public interface ILotService
    {
        Task AssignBoxToLot(int boxId, int lotId);
        Task ConfirmLots(List<int> lotIds);
        Task AutoAssignBoxesToLots(int warehouseId);

        Task<IEnumerable<Lot>> GetAllAsync();
    }
}
