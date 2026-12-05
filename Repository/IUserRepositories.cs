using Entities;
using MyWebApi.Models.Database;
using Repositories.Models;

namespace Repositories
{
    public interface IUserRepositories
    {
        Task<User> AddUser(User user);
        User GetUser(userLogin loginuser);
        Task UpdateUser(int id, User updateuser);
    }
}