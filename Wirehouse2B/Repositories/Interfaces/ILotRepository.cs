using Wirehouse2B.Domain.Entities;

namespace Wirehouse2B.Repositories.Interfaces
{
    public interface ILotRepository
    {
        Task<Lot> AddAsync(Lot lot);
        Task<Lot?> GetByIdAsync(int id);
        Task UpdateAsync(Lot lot);
        Task<IEnumerable<Lot>> GetAllAsync();
        Task SaveChangesAsync();


    }
}
