using Repositories;
using Repositories.Models;

namespace Tests.Repositories
{
    public class UserRepositoriesTests : RepositoryTestBase
    {
        private readonly UserRepositories userRepository;

        public UserRepositoriesTests(DatabaseFixture database) : base(database)
        {
            userRepository = new UserRepositories(Context);
        }

        [Fact]
        public async Task AddUser_NewUser_SavesUserWithNewId()
        {
            User addedUser = await userRepository.AddUser(CreateUser("user@example.com"));
            ForgetLoadedEntities();

            User? savedUser = await userRepository.GetUserById(addedUser.UserId);

            Assert.True(addedUser.UserId > 0);
            Assert.Equal("user@example.com", savedUser?.Email);
        }

        [Fact]
        public async Task AddUser_EmailTaken_ThrowsEmailTakenException()
        {
            await Save(CreateUser("user@example.com"));

            await Assert.ThrowsAsync<EmailTakenException>(() => userRepository.AddUser(CreateUser("user@example.com")));
        }

        [Fact]
        public async Task GetUserById_MissingUser_ReturnsNull()
        {
            Assert.Null(await userRepository.GetUserById(-1));
        }

        [Fact]
        public async Task GetUserByEmail_ExistingEmail_ReturnsItsUser()
        {
            await Save(CreateUser("first@example.com"), CreateUser("second@example.com"));

            User? result = await userRepository.GetUserByEmail("second@example.com");

            Assert.Equal("second@example.com", result?.Email);
        }

        [Fact]
        public async Task GetUserByEmail_UnknownEmail_ReturnsNull()
        {
            Assert.Null(await userRepository.GetUserByEmail("unknown@example.com"));
        }

        [Fact]
        public async Task UpdateUser_ChangedName_SavesChange()
        {
            User user = CreateUser("user@example.com");
            await Save(user);
            user.FirstName = "Noa";

            await userRepository.UpdateUser(user);
            ForgetLoadedEntities();

            User? savedUser = await userRepository.GetUserById(user.UserId);
            Assert.Equal("Noa", savedUser?.FirstName);
        }

        [Fact]
        public async Task UpdateUser_EmailOfAnotherUser_ThrowsEmailTakenException()
        {
            User user = CreateUser("user@example.com");
            await Save(user, CreateUser("taken@example.com"));
            user.Email = "taken@example.com";

            await Assert.ThrowsAsync<EmailTakenException>(() => userRepository.UpdateUser(user));
        }

        private static User CreateUser(string email)
        {
            return new User { Email = email, FirstName = "Dan", Password = "stored-hash" };
        }
    }
}
