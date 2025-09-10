using PostingAppBackEnd.Models;

namespace PostingAppBackEnd.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<List<User>> GetAllAsync();
    Task<User> AddAsync(User user);
}
