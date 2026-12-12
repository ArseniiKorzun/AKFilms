using Cinema.Domain.Entities;

namespace Cinema.DataAccess.Repositories
{
    public interface ITariffPlanRepository
    {
        Task<List<TariffPlan>> GetAllAsync();
        Task<TariffPlan> GetByIdAsync(int id);
    }
}
