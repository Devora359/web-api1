using Repositories.Models;

namespace Services
{
    public interface IUserService
    {
        Task<User> AddUser(User user);
        User GetUser(userLogin userLogin);
        Task updateUser(int id, User userToUpdate);
    }
}