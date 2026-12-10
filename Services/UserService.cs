using System;
using System.Collections.Generic;
using System.Text;
using Repositories;
using Repositories.Models;


namespace Services
{
    public class UserService : IUserService
    {

        private IUserRepositories userRepository;

        public UserService(IUserRepositories userRepository)
        {
            this.userRepository = userRepository;
        }

        public async Task<User> AddUser(User user)
        {
            return await userRepository.AddUser(user);
        }
        public User GetUser(userLogin logInUser)
        {
            return userRepository.GetUser(logInUser);
        }
        public async Task updateUser(int id, User updateuser)
        {
            await userRepository.UpdateUser(id, updateuser);
        }
    }
}
