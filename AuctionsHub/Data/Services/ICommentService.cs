using AuctionsHub.Models;

namespace AuctionsHub.Data.Services
{
    public interface ICommentService
    {
        Task Add(Comment comment);
    }
}
