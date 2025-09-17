using Wirehouse2B.Domain.Entities;

namespace Wirehouse2B.Services.Interfaces
{
    public interface IWarehouseService
    {
        Task<IEnumerable<Warehouse>> GetAllAsync();
        //to check validation of warehouse id and i use it in creating picking
        Task<Warehouse> GetByIdAsync(int id);
    }
}
