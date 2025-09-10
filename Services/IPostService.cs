using PostingAppBackEnd.Models;

namespace PostingAppBackEnd.Services;

public interface IPostService
{
    Task<List<Post>> GetPostsAsync();
    Task<Post> CreatePostAsync(string title, string content, int authorId);
}
