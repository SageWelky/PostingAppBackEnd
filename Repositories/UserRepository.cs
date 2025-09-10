using PostingAppBackEnd.Data;
using PostingAppBackEnd.Models;
using Microsoft.EntityFrameworkCore;

namespace PostingAppBackEnd.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public async Task<User?> GetByIdAsync(int id) =>
        await _db.Users.Include(u => u.Posts).FirstOrDefaultAsync(u => u.Id == id);

    public async Task<List<User>> GetAllAsync() =>
        await _db.Users.Include(u => u.Posts).ToListAsync();

    public async Task<User> AddAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }
}
