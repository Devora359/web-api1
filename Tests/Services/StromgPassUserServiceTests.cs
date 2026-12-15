using Services;

namespace Tests.Services
{
    public class StromgPassUserServiceTests
    {
        [Theory]
        [InlineData("123456", 0)]
        [InlineData("teal-Harbor!92-window", 4)]
        public void GetStrongPass_Password_ReturnsScore(string password, int expectedScore)
        {
            Assert.Equal(expectedScore, new StromgPassUserService().GetStrongPass(password));
        }

        [Fact]
        public void GetStrongPass_EmptyPassword_ReturnsZero()
        {
            Assert.Equal(0, new StromgPassUserService().GetStrongPass(""));
        }
    }
}
