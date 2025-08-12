using Xunit;
using RetoSeguridadConsole.Models;

namespace RetoSeguridadConsole.Tests
{
    public class UserTests
    {
        [Fact]
        public void Password_Should_Not_Be_NullOrEmpty()
        {
            var u = new User { Username = "a", Password = "p" };
            Assert.False(string.IsNullOrEmpty(u.Password));
        }
    }
}
