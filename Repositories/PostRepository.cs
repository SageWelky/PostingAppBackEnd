using PostingAppBackEnd.Data;
using PostingAppBackEnd.Models;
using Microsoft.EntityFrameworkCore;

namespace PostingAppBackEnd.Repositories;

public class PostRepository : IPostRepository
{
    private readonly AppDbContext _db;
    public PostRepository(AppDbContext db) => _db = db;

    public async Task<List<Post>> GetAllAsync() =>
        await _db.Posts.Include(p => p.Author).ToListAsync();

    public async Task<Post> AddAsync(Post post)
    {
        _db.Posts.Add(post);
        await _db.SaveChangesAsync();
        return post;
    }
}
