using Wirehouse2B.Domain.Entities;

namespace Wirehouse2B.Services.Interfaces
{
    public interface IPickingService
    {
        Task<IEnumerable<Picking>> GetAllAsync();
        Task<Picking> CreatePickingAsync(Picking picking);

        Task<bool> ConfirmSortedAsync(int pickingId);
        Task MarkAsBoxed(int pickingId);


    }
}
