using Repositories.Models;

namespace Repositories
{
    public interface IUserRepositories
    {
        Task<User> AddUser(User user);
        Task<User?> GetUserById(int id);
        Task<User?> GetUserByEmail(string email);
        Task UpdateUser(User user);
    }
}
