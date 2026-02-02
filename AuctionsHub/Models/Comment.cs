using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuctionsHub.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public string Content { get; set; }

        [Required]
        public string? UserId { get; set; }
        [ForeignKey("UserId")]

        public IdentityUser? User { get; set; }

        public int? ListingId { get; set; }
        [ForeignKey("ListingId")]

        public Listing? Listing { get; set; }
    }
}
