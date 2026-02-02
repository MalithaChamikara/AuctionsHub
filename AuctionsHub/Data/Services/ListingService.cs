using AuctionsHub.Models;
using Microsoft.EntityFrameworkCore;

namespace AuctionsHub.Data.Services
{
    public class ListingService : IListingService
    {
        private readonly ApplicationDbContext _context;

        public ListingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<Listing> GetAll()
        {
            var listings = _context.Listings.Include(li => li.User);
            return listings;
        }

        public async Task Add(Listing listing) 
        { 
            _context.Listings.Add(listing);
            await _context.SaveChangesAsync();
        }

        public async Task<Listing> GetById(int? id)
        {
             var listing = await _context.Listings
                .Include(li => li.User)
                .Include(li => li.Comments)
                .Include(li => li.Bids)
                .ThenInclude(li => li.User)
                .FirstOrDefaultAsync(li => li.Id == id);
            return listing;
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }
    }
}
