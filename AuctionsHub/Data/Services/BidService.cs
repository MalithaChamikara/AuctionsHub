using AuctionsHub.Models;
using Microsoft.EntityFrameworkCore;

namespace AuctionsHub.Data.Services
{
    public class BidService : IBidService
    {
        private readonly ApplicationDbContext _context;

        public BidService(ApplicationDbContext context)
        {
            _context = context;
        }
            
        public async Task Add(Bid bid)
        {
           _context.Bids.Add(bid);
            await _context.SaveChangesAsync();
        }

        public IQueryable<Bid> GetAll()
        {
            var bids = from b in _context.Bids.Include(b => b.Listing).ThenInclude(b => b.User)
                       select b;
            return bids;
        }
    }
}
