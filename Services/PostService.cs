using PostingAppBackEnd.Models;
using PostingAppBackEnd.Repositories;

namespace PostingAppBackEnd.Services;

public class PostService : IPostService
{
    private readonly IPostRepository _postRepo;
    private readonly IUserRepository _userRepo;

    public PostService(IPostRepository postRepo, IUserRepository userRepo)
    {
        _postRepo = postRepo;
        _userRepo = userRepo;
    }

    public async Task<List<Post>> GetPostsAsync()
    {
        return await _postRepo.GetAllAsync();
    }

    public async Task<Post> CreatePostAsync(string title, string content, int authorId)
    {
        var author = await _userRepo.GetByIdAsync(authorId);
        if (author is null)
            throw new InvalidOperationException($"Author with id {authorId} does not exist.");

        var post = new Post
        {
            Title = title,
            Content = content,
            AuthorId = authorId,
            Author = author
        };

        var created = await _postRepo.AddAsync(post);
        return created;
    }
}
