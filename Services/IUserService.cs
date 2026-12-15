using DTOs;
using Repositories;

namespace Services
{
    public interface IUserService
    {
        /// <exception cref="WeakPasswordException" />
        /// <exception cref="EmailTakenException" />
        Task<UserDTO> AddUser(UserRegisterDTO newUser);
        Task<UserDTO?> GetUserById(int id);

        /// <returns>The user, or null if the email or password is wrong.</returns>
        Task<UserDTO?> Login(UserLoginDTO loginUser);

        /// <returns>The updated user, or null if it does not exist.</returns>
        /// <exception cref="WeakPasswordException" />
        /// <exception cref="EmailTakenException" />
        Task<UserDTO?> UpdateUser(int id, UserUpdateDTO userToUpdate);
    }
}
