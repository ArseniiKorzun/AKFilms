using Cinema.DataAccess.Context;
using Cinema.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cinema.DataAccess.Repositories
{
    public class TariffPlanRepository : ITariffPlanRepository
    {
        private readonly AppDbContext _context;

        public TariffPlanRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<List<TariffPlan>> GetAllAsync() => _context.TariffPlans.OrderBy(p => p.Id).ToListAsync();

        public Task<TariffPlan> GetByIdAsync(int id) => _context.TariffPlans.FirstOrDefaultAsync(p => p.Id == id);
    }
}
