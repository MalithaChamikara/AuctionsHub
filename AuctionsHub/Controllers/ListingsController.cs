using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AuctionsHub.Data;
using AuctionsHub.Models;
using AuctionsHub.Data.Services;
using System.Security.Claims;

namespace AuctionsHub.Controllers
{
    public class ListingsController : Controller
    {
        private readonly IListingService _listingService;
        private readonly IBidService _bidService;
        private readonly ICommentService _commentService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ListingsController(IListingService listingService, IWebHostEnvironment webHostEnvironment,IBidService bidService, ICommentService commentService)
        {
            _listingService = listingService;
            _webHostEnvironment = webHostEnvironment;
            _bidService = bidService;
            _commentService = commentService;
        }

        // GET: Listings
        public async Task<IActionResult> Index(int? pageNumber,string? searchString)
        {
            var listings = _listingService.GetAll();
            int pageSize = 3;


            // Implement paging functionaloity
            if(!string.IsNullOrEmpty(searchString))
            {
                listings = listings.Where(li => li.Title.Contains(searchString));
                return View(await PaginatedList<Listing>.CreateAsync(listings.Where(li => li.IsSold == false).AsNoTracking(), pageNumber ?? 1, pageSize));
            }

            return View(await PaginatedList<Listing>.CreateAsync(listings.Where(li => li.IsSold == false).AsNoTracking(), pageNumber ?? 1, pageSize));

        }

        // My Listings 
        public async Task<IActionResult> MyListings(int? pageNumber)
        {
            var listings = _listingService.GetAll();
            int pageSize = 3;


            // Implement paging functionality

            return View("Index",await PaginatedList<Listing>.CreateAsync(listings.Where(li => li.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier)).AsNoTracking(), pageNumber ?? 1, pageSize));

        }

        public async Task<IActionResult> MyBids(int? pageNumber)
        {
            var bids = _bidService.GetAll();
            int pageSize = 3;


            // Implement paging functionality

            return View("MyBids", await PaginatedList<Bid>.CreateAsync(bids.Where(li => li.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier)).AsNoTracking(), pageNumber ?? 1, pageSize));

        }

        // GET: Listings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var listing = await _listingService.GetById(id);
            if (listing == null)
            {
                return NotFound();
            }

            return View(listing);
        }

        // GET: Listings/Create
        public IActionResult Create()
        {
            
            return View();
        }

        // POST: Listings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ListingVM listing)
        {
            // Check if the listing contain image
            if (listing.Image != null)
            {
                // Specify the upload directory
                string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "Images");
                string fileName = listing.Image.FileName; //Name of the file
                // Configure file path on Images dir
                string filePath = Path.Combine(uploadDir, fileName);
                Console.WriteLine("filepath",filePath);

                // Create a file stream with specified filePath
                using (var fileStream = new FileStream(filePath,FileMode.Create))
                {
                    // Copies the contents of uploaded files into target stream
                    listing.Image.CopyTo(fileStream);
                }

                // Create a  new listing obj
                var listingObj = new Listing
                {
                    Title = listing.Title,
                    Description = listing.Description,
                    Price = listing.Price,
                    UserId = listing.UserId,
                    ImagePath = fileName,
                };

                //Save the listing on db
                await _listingService.Add(listingObj);
                // Trigger index action
                return RedirectToAction("index");

            }
            return View(listing);
            
        }

        // Here the Bind annotation used for match the exact data receieved here
        // Create a bid
        [HttpPost]
        public async Task<ActionResult> AddBid([Bind("Id,Price,ListingId,UserId")] Bid bid)
        {
            if(ModelState.IsValid)
            {
                 await _bidService.Add(bid);
            }

            // Update the listing's price
            var listing = await _listingService.GetById(bid.ListingId);
            listing.Price = bid.Price;
            await _listingService.SaveChanges();
            return View("Details", listing);
        }

        // Close a bid
        public async Task<ActionResult> CloseBidding(int id)
        {
            var listing = await _listingService.GetById(id);
            listing.IsSold = true;
            await _listingService.SaveChanges();
            return View("Details", listing);
        }

        // Add comment
        [HttpPost]
        public async Task<ActionResult> AddComment([Bind("Id,Content,ListingId,UserId")] Comment comment)
        {
            if(ModelState.IsValid)
            {
                await _commentService.Add(comment);
            }
            var listing = await _listingService.GetById(comment.ListingId);
            return View("Details", listing);
        }

    }
}
