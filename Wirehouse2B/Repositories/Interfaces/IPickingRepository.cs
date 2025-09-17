using Wirehouse2B.Data;
using Wirehouse2B.Domain.Entities;

namespace Wirehouse2B.Repositories.Interfaces
{
    public interface IPickingRepository
    {
        Task<IEnumerable<Picking>> GetAllAsync();
        Task<Picking> AddAsync(Picking picking);

        //to check if the picking id is found and include with it transfer to check status
        Task<Picking?> GetByIdAsync(int id);
        Task UpdateAsync(Picking picking);
    }
}
