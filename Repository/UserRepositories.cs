using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Repositories
{
    public class UserRepositories : IUserRepositories
    {
        ShopContext _context;
        public UserRepositories(ShopContext context)
        {
            _context = context;
        }
        public async Task<User> AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await SaveChanges();
            return user;
        }
        public async Task<User?> GetUserById(int id)
        {
            return await _context.Users.FindAsync(id);
        }
        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task UpdateUser(User user)
        {
            _context.Users.Update(user);
            await SaveChanges();
        }

        // The unique index on email also catches two requests that arrive at the same moment.
        private async Task SaveChanges()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
            {
                throw new EmailTakenException();
            }
        }
    }
}
