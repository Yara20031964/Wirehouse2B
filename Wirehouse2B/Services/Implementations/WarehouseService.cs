using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Repositories.Interfaces;
using Wirehouse2B.Services.Interfaces;

namespace Wirehouse2B.Services.Implementations
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IWarehouseRepository _repository;

        public WarehouseService(IWarehouseRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Warehouse>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Warehouse> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}
