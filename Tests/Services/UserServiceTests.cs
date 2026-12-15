using DTOs;
using Microsoft.AspNetCore.Identity;
using Moq;
using Repositories;
using Repositories.Models;
using Services;

namespace Tests.Services
{
    public class UserServiceTests
    {
        private const string Email = "user@example.com";
        private const string StrongPassword = "teal-Harbor!92-window";

        private readonly Mock<IUserRepositories> userRepository = new Mock<IUserRepositories>();
        private readonly PasswordHasher<User> passwordHasher = new PasswordHasher<User>();
        private readonly UserService userService;

        public UserServiceTests()
        {
            userService = new UserService(userRepository.Object, passwordHasher, new StromgPassUserService());
        }

        [Theory]
        [InlineData("123456")]
        [InlineData("Password1")]
        public async Task AddUser_WeakPassword_ThrowsAndDoesNotSave(string password)
        {
            UserRegisterDTO newUser = new UserRegisterDTO(Email, password, null, null);

            await Assert.ThrowsAsync<WeakPasswordException>(() => userService.AddUser(newUser));

            userRepository.Verify(repository => repository.AddUser(It.IsAny<User>()), Times.Never);
        }

        [Theory]
        [InlineData(2, false)]
        [InlineData(3, true)]
        public async Task AddUser_StrengthAroundMinimum_AcceptsOnlyFromThree(int strength, bool isAccepted)
        {
            Mock<IStromgPassUserService> strengthService = new Mock<IStromgPassUserService>();
            strengthService.Setup(service => service.GetStrongPass(StrongPassword)).Returns(strength);
            userRepository.Setup(repository => repository.AddUser(It.IsAny<User>())).ReturnsAsync((User user) => user);
            UserService service = new UserService(userRepository.Object, passwordHasher, strengthService.Object);

            Exception? exception = await Record.ExceptionAsync(
                () => service.AddUser(new UserRegisterDTO(Email, StrongPassword, null, null)));

            Assert.Equal(isAccepted, exception == null);
        }

        [Fact]
        public async Task AddUser_EmailTaken_ThrowsAndDoesNotSave()
        {
            userRepository.Setup(repository => repository.GetUserByEmail(Email)).ReturnsAsync(new User { Email = Email });
            UserRegisterDTO newUser = new UserRegisterDTO(Email, StrongPassword, null, null);

            await Assert.ThrowsAsync<EmailTakenException>(() => userService.AddUser(newUser));

            userRepository.Verify(repository => repository.AddUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task AddUser_ValidUser_SavesHashedPasswordAndReturnsUser()
        {
            User? savedUser = null;
            userRepository.Setup(repository => repository.AddUser(It.IsAny<User>()))
                .Callback<User>(user => savedUser = user)
                .ReturnsAsync((User user) => user);

            UserDTO result = await userService.AddUser(new UserRegisterDTO(Email, StrongPassword, "Dan", "Levi"));

            Assert.Equal(new UserDTO(0, Email, "Dan", "Levi"), result);
            Assert.NotNull(savedUser);
            Assert.True(IsHashOf(StrongPassword, savedUser));
        }

        [Fact]
        public async Task GetUserById_ExistingUser_ReturnsUser()
        {
            userRepository.Setup(repository => repository.GetUserById(5))
                .ReturnsAsync(new User { UserId = 5, Email = Email, FirstName = "Dan", LastName = "Levi" });

            UserDTO? result = await userService.GetUserById(5);

            Assert.Equal(new UserDTO(5, Email, "Dan", "Levi"), result);
        }

        [Fact]
        public async Task GetUserById_MissingUser_ReturnsNull()
        {
            Assert.Null(await userService.GetUserById(5));
        }

        [Fact]
        public async Task Login_CorrectPassword_ReturnsUserWithoutUpdating()
        {
            SetupStoredUser(passwordHasher.HashPassword(new User(), StrongPassword));

            UserDTO? result = await userService.Login(new UserLoginDTO(Email, StrongPassword));

            Assert.Equal(5, result?.UserId);
            userRepository.Verify(repository => repository.UpdateUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNull()
        {
            SetupStoredUser(passwordHasher.HashPassword(new User(), StrongPassword));

            Assert.Null(await userService.Login(new UserLoginDTO(Email, "wrong")));
        }

        [Fact]
        public async Task Login_UnknownEmail_ReturnsNull()
        {
            Assert.Null(await userService.Login(new UserLoginDTO(Email, StrongPassword)));
        }

        [Fact]
        public async Task Login_NoStoredPassword_ReturnsNull()
        {
            SetupStoredUser(null);

            Assert.Null(await userService.Login(new UserLoginDTO(Email, StrongPassword)));
        }

        // The old nchar(20) column padded passwords with spaces.
        [Theory]
        [InlineData("old-password        ", "old-password")]
        [InlineData("exactly-20-character", "exactly-20-character")]
        public async Task Login_OldPlainTextPassword_ReplacesItWithHash(string storedPassword, string password)
        {
            User user = SetupStoredUser(storedPassword);

            UserDTO? result = await userService.Login(new UserLoginDTO(Email, password));

            Assert.NotNull(result);
            Assert.True(IsHashOf(password, user));
            userRepository.Verify(repository => repository.UpdateUser(user), Times.Once);
        }

        [Fact]
        public async Task Login_WrongOldPlainTextPassword_ReturnsNullAndKeepsPassword()
        {
            User user = SetupStoredUser("old-password");

            UserDTO? result = await userService.Login(new UserLoginDTO(Email, "wrong"));

            Assert.Null(result);
            Assert.Equal("old-password", user.Password);
            userRepository.Verify(repository => repository.UpdateUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task UpdateUser_MissingUser_ReturnsNull()
        {
            Assert.Null(await userService.UpdateUser(5, new UserUpdateDTO(Email, null, null, null)));
        }

        [Fact]
        public async Task UpdateUser_EmailOfAnotherUser_ThrowsAndDoesNotSave()
        {
            SetupStoredUser("stored-hash");
            userRepository.Setup(repository => repository.GetUserByEmail("taken@example.com"))
                .ReturnsAsync(new User { UserId = 6 });
            UserUpdateDTO update = new UserUpdateDTO("taken@example.com", null, null, null);

            await Assert.ThrowsAsync<EmailTakenException>(() => userService.UpdateUser(5, update));

            userRepository.Verify(repository => repository.UpdateUser(It.IsAny<User>()), Times.Never);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task UpdateUser_NoNewPassword_UpdatesDetailsAndKeepsPassword(string? password)
        {
            User user = SetupStoredUser("stored-hash");

            UserDTO? result = await userService.UpdateUser(5, new UserUpdateDTO(Email, password, "Noa", "Cohen"));

            Assert.Equal(new UserDTO(5, Email, "Noa", "Cohen"), result);
            Assert.Equal("stored-hash", user.Password);
            userRepository.Verify(repository => repository.UpdateUser(user), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_WeakPassword_ThrowsAndChangesNothing()
        {
            User user = SetupStoredUser("stored-hash");
            UserUpdateDTO update = new UserUpdateDTO("new@example.com", "Password1", null, null);

            await Assert.ThrowsAsync<WeakPasswordException>(() => userService.UpdateUser(5, update));

            Assert.Equal(Email, user.Email);
            Assert.Equal("stored-hash", user.Password);
            userRepository.Verify(repository => repository.UpdateUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task UpdateUser_NewPassword_SavesHash()
        {
            User user = SetupStoredUser("stored-hash");

            await userService.UpdateUser(5, new UserUpdateDTO(Email, StrongPassword, null, null));

            Assert.True(IsHashOf(StrongPassword, user));
        }

        private User SetupStoredUser(string? storedPassword)
        {
            User user = new User { UserId = 5, Email = Email, Password = storedPassword };
            userRepository.Setup(repository => repository.GetUserById(5)).ReturnsAsync(user);
            userRepository.Setup(repository => repository.GetUserByEmail(Email)).ReturnsAsync(user);
            return user;
        }

        private bool IsHashOf(string password, User user)
        {
            return user.Password != password
                && passwordHasher.VerifyHashedPassword(user, user.Password, password) == PasswordVerificationResult.Success;
        }
    }
}
