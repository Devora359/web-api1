using DTOs;
using Microsoft.AspNetCore.Identity;
using Repositories;
using Repositories.Models;

namespace Services
{
    public class UserService : IUserService
    {
        // The old password column was nchar(20); hashes are always longer than that.
        private const int MaxPlainTextPasswordLength = 20;

        // On the zxcvbn scale of 0 (weakest) to 4 (strongest).
        private const int MinPasswordStrength = 3;

        private IUserRepositories userRepository;
        private IPasswordHasher<User> passwordHasher;
        private IStromgPassUserService passwordStrengthService;

        public UserService(IUserRepositories userRepository, IPasswordHasher<User> passwordHasher, IStromgPassUserService passwordStrengthService)
        {
            this.userRepository = userRepository;
            this.passwordHasher = passwordHasher;
            this.passwordStrengthService = passwordStrengthService;
        }

        public async Task<UserDTO> AddUser(UserRegisterDTO newUser)
        {
            EnsurePasswordIsStrong(newUser.Password);

            if (await userRepository.GetUserByEmail(newUser.Email) != null)
                throw new EmailTakenException();

            User user = new User { Email = newUser.Email, FirstName = newUser.FirstName, LastName = newUser.LastName };
            user.Password = passwordHasher.HashPassword(user, newUser.Password);
            return (await userRepository.AddUser(user)).ToDTO();
        }

        public async Task<UserDTO?> GetUserById(int id)
        {
            User? user = await userRepository.GetUserById(id);
            return user?.ToDTO();
        }

        public async Task<UserDTO?> Login(UserLoginDTO loginUser)
        {
            User? user = await userRepository.GetUserByEmail(loginUser.Email);
            if (user?.Password == null)
                return null;

            string storedPassword = user.Password.TrimEnd();
            if (storedPassword.Length <= MaxPlainTextPasswordLength)
            {
                // User created before passwords were hashed: check once, then replace with a hash.
                if (storedPassword != loginUser.Password)
                    return null;
                user.Password = passwordHasher.HashPassword(user, loginUser.Password);
                await userRepository.UpdateUser(user);
            }
            else if (passwordHasher.VerifyHashedPassword(user, storedPassword, loginUser.Password) == PasswordVerificationResult.Failed)
            {
                return null;
            }
            return user.ToDTO();
        }

        public async Task<UserDTO?> UpdateUser(int id, UserUpdateDTO userToUpdate)
        {
            User? user = await userRepository.GetUserById(id);
            if (user == null)
                return null;

            bool hasNewPassword = !string.IsNullOrEmpty(userToUpdate.Password);
            if (hasNewPassword)
                EnsurePasswordIsStrong(userToUpdate.Password!);

            User? emailOwner = await userRepository.GetUserByEmail(userToUpdate.Email);
            if (emailOwner != null && emailOwner.UserId != id)
                throw new EmailTakenException();

            user.Email = userToUpdate.Email;
            user.FirstName = userToUpdate.FirstName;
            user.LastName = userToUpdate.LastName;
            if (hasNewPassword)
                user.Password = passwordHasher.HashPassword(user, userToUpdate.Password!);
            await userRepository.UpdateUser(user);
            return user.ToDTO();
        }

        private void EnsurePasswordIsStrong(string password)
        {
            if (passwordStrengthService.GetStrongPass(password) < MinPasswordStrength)
                throw new WeakPasswordException();
        }
    }
}
