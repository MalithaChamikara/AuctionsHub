using AuctionsHub.Models;

namespace AuctionsHub.Data.Services
{
    public interface IBidService
    {
        Task Add(Bid bid);

        IQueryable<Bid> GetAll();
    }
}
