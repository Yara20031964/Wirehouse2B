using Microsoft.EntityFrameworkCore;
using Wirehouse2B.Data;
using Wirehouse2B.Domain.Entities;
using Wirehouse2B.Repositories.Interfaces;

namespace Wirehouse2B.Repositories.Implementations
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly AppDbContext _appDbContext;

        public WarehouseRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        //Why we add AsNoTracking l2n al hadaf bas kr2at bynat msh m7taga ar2ab ai t8ior fda y5ali asra3 wi a5af
        public async Task<IEnumerable<Warehouse>> GetAllAsync()
        {
            return await _appDbContext.Warehouses.AsNoTracking().ToListAsync();
        }
        public async Task<Warehouse> GetByIdAsync(int id)
        {
            return await _appDbContext.Warehouses.FirstOrDefaultAsync(w => w.id == id);
        }
    }
}
