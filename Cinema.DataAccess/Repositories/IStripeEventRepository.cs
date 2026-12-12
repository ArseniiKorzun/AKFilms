namespace Cinema.DataAccess.Repositories
{
    public interface IStripeEventRepository
    {
        // Повертає false, якщо подію вже оброблено.
        Task<bool> TryAddAsync(string eventId);
        Task RemoveAsync(string eventId);
    }
}
