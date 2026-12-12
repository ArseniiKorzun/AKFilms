using Cinema.DataAccess.Context;
using Cinema.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cinema.DataAccess.Repositories
{
    public class StripeEventRepository : IStripeEventRepository
    {
        private readonly AppDbContext _context;

        public StripeEventRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> TryAddAsync(string eventId)
        {
            var entry = _context.ProcessedStripeEvents.Add(new ProcessedStripeEvent { Id = eventId, ProcessedAt = DateTime.UtcNow });
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException)
            {
                entry.State = EntityState.Detached;
                return false;
            }
        }

        public async Task RemoveAsync(string eventId)
        {
            var processed = await _context.ProcessedStripeEvents.FindAsync(eventId);
            if (processed == null)
                return;

            _context.ProcessedStripeEvents.Remove(processed);
            await _context.SaveChangesAsync();
        }
    }
}
