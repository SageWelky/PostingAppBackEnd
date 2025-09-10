using PostingAppBackEnd.Models;

namespace PostingAppBackEnd.Repositories;

public interface IPostRepository
{
    Task<List<Post>> GetAllAsync();
    Task<Post> AddAsync(Post post);
}
