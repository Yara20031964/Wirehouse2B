using Wirehouse2B.Domain.Entities;

namespace Wirehouse2B.Repositories.Interfaces
{
    public interface IWarehouseRepository
    {
        Task<IEnumerable<Warehouse>> GetAllAsync();

        //dih 3ashan a make sure an al warehous dih maogoda bal fa3al abl ma 2a3aml creat to picking
        Task<Warehouse> GetByIdAsync(int id);
    }
}
