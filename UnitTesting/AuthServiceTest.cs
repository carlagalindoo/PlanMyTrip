using Microsoft.VisualStudio.TestTools.UnitTesting;
using PlanMyTrip.BLL.Services;
using PlanMyTrip.Domain.Interfaces;
using PlanMyTrip.Domain.Models;


namespace PlanMyTrip.Tests
{
    // Fake repository for testing
    public class FakeUserRepository : IUserRepository
    {
        private List<User> users = new List<User>();

        public void Add(User user)
        {
            users.Add(user);
        }

        public User? GetByEmail(string email)
        {
            return users.FirstOrDefault(u => u.Email == email);
        }
    }

    [TestClass]
    public class AuthServiceTests
    {
        [TestMethod]
        public void TestRegister()
        {
            // Arrange
            FakeUserRepository repo = new FakeUserRepository();
            AuthService auth = new AuthService(repo);

            // Act
            auth.Register(
                "John",
                "john@test.com",
                "123456"
            );

            // Assert
            User? user = repo.GetByEmail("john@test.com");

            Assert.IsNotNull(user);
            Assert.AreEqual("John", user.Name);
        }

        [TestMethod]

        public void TestRegisterDuplicateEmail()
        {
            // Arrange
            FakeUserRepository repo = new FakeUserRepository();
            AuthService auth = new AuthService(repo);

            auth.Register(
                "John",
                "john@test.com",
                "123456"
            );

            // Act
            Assert.Throws<ArgumentException>(() =>
            { 
            auth.Register(
                "Mike",
                "john@test.com",
                "abcdef"
            );
            });
        }

        [TestMethod]
        public void TestLoginSuccess()
        {
            
            FakeUserRepository repo = new FakeUserRepository();
            AuthService auth = new AuthService(repo);

            auth.Register(
                "John",
                "john@test.com",
                "123456"
            );

            
            User? result = auth.Login(
                "john@test.com",
                "123456"
            );

            
            Assert.IsNotNull(result);
            Assert.AreEqual("John", result.Name);
        }

        [TestMethod]
        public void TestLoginWrongPassword()
        {
            // Arrange
            FakeUserRepository repo = new FakeUserRepository();
            AuthService auth = new AuthService(repo);

            auth.Register(
                "John",
                "john@test.com",
                "123456"
            );

            // Act
            User? result = auth.Login(
                "john@test.com",
                "wrongpassword"
            );

            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void TestLoginUserNotFound()
        {
            // Arrange
            FakeUserRepository repo = new FakeUserRepository();
            AuthService auth = new AuthService(repo);

            // Act
            User? result = auth.Login(
                "unknown@test.com",
                "123456"
            );

            // Assert
            Assert.IsNull(result);
        }
    }
}