using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StudentManagementEF.Controllers;
using StudentManagementEF.Data;
using StudentManagementEF.Models;
using StudentManagementEF.Services;

namespace StudentManagementEF.Tests
{
    public class AccountControllerTests
    {
        private readonly Mock<IAccountRepository> _mockRepository = new();
        private readonly Mock<IPasswordService> _mockPasswordService = new();
        private readonly Mock<IJwtService> _mockJwtService = new();
        private readonly AccountController _controller;

        public AccountControllerTests()
        {
            _controller = new AccountController(
                _mockRepository.Object,
                _mockPasswordService.Object,
                _mockJwtService.Object,
                NullLogger<AccountController>.Instance);
        }

        private static RegisterRequest ValidRegister(string designation = "Student") => new()
        {
            Name = "Asha",
            DOB = new DateTime(2000, 1, 15),
            Designation = designation,
            Email = "Asha@Test.com",
            Password = "Password@123"
        };

        // ---------------- Register ----------------

        [Fact]
        public void Register_ValidRequest_ReturnsOk_AndStoresHashedLowercaseEmail()
        {
            _mockRepository.Setup(r => r.EmailExists(It.IsAny<string>())).Returns(false);
            _mockPasswordService.Setup(p => p.HashPassword(It.IsAny<Account>(), "Password@123")).Returns("hashed");
            _mockRepository.Setup(r => r.Add(It.IsAny<Account>())).Returns((Account a) => a);

            var result = _controller.Register(ValidRegister());

            Assert.IsType<OkObjectResult>(result);
            _mockRepository.Verify(r => r.Add(It.Is<Account>(a =>
                a.Email == "asha@test.com" &&
                a.PasswordHash == "hashed" &&
                a.Designation == "Student")), Times.Once);
        }

        [Fact]
        public void Register_DuplicateEmail_ReturnsConflict()
        {
            _mockRepository.Setup(r => r.EmailExists("asha@test.com")).Returns(true);

            var result = _controller.Register(ValidRegister());

            Assert.IsType<ConflictObjectResult>(result);
            _mockRepository.Verify(r => r.Add(It.IsAny<Account>()), Times.Never);
        }

        [Fact]
        public void Register_NullRequest_ReturnsBadRequest()
        {
            Assert.IsType<BadRequestObjectResult>(_controller.Register(null!));
        }

        [Fact]
        public void Register_InvalidModelState_ReturnsBadRequest()
        {
            _controller.ModelState.AddModelError("Email", "Invalid email.");

            Assert.IsType<BadRequestObjectResult>(_controller.Register(ValidRegister()));
        }

        [Fact]
        public void Register_FutureDateOfBirth_ReturnsBadRequest()
        {
            var request = ValidRegister();
            request.DOB = DateTime.Today.AddDays(1);

            Assert.IsType<BadRequestObjectResult>(_controller.Register(request));
        }

        [Fact]
        public void Register_WhenDbUpdateException_ReturnsConflict()
        {
            _mockRepository.Setup(r => r.EmailExists(It.IsAny<string>())).Returns(false);
            _mockPasswordService.Setup(p => p.HashPassword(It.IsAny<Account>(), It.IsAny<string>())).Returns("hashed");
            _mockRepository.Setup(r => r.Add(It.IsAny<Account>()))
                           .Throws(new DbUpdateException("Unique index violated", new Exception()));

            Assert.IsType<ConflictObjectResult>(_controller.Register(ValidRegister()));
        }

        [Fact]
        public void Register_WhenUnexpectedException_Returns500()
        {
            _mockRepository.Setup(r => r.EmailExists(It.IsAny<string>()))
                           .Throws(new InvalidOperationException("DB down"));

            var result = _controller.Register(ValidRegister());

            Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
        }

        // ---------------- Login ----------------

        [Fact]
        public void Login_ValidCredentials_ReturnsOk_WithTokenAndRole()
        {
            var account = new Account { AccountId = 1, Name = "Mrs. Rao", Email = "rao@test.com", Designation = "Teacher", PasswordHash = "hash" };
            _mockRepository.Setup(r => r.GetByEmail("rao@test.com")).Returns(account);
            _mockPasswordService.Setup(p => p.VerifyPassword(account, "Password@123")).Returns(true);
            _mockJwtService.Setup(j => j.GenerateToken(account)).Returns("jwt-token");

            var result = _controller.Login(new LoginRequest { Email = "Rao@Test.com", Password = "Password@123" });

            var ok = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<LoginResponse>(ok.Value);
            Assert.Equal("jwt-token", response.Token);
            Assert.Equal("Teacher", response.Designation);
            Assert.Equal("Mrs. Rao", response.Name);
        }

        [Fact]
        public void Login_UnknownEmail_ReturnsUnauthorized()
        {
            _mockRepository.Setup(r => r.GetByEmail(It.IsAny<string>())).Returns((Account?)null);

            var result = _controller.Login(new LoginRequest { Email = "nobody@test.com", Password = "x" });

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public void Login_WrongPassword_ReturnsUnauthorized()
        {
            var account = new Account { Email = "a@test.com", PasswordHash = "hash" };
            _mockRepository.Setup(r => r.GetByEmail("a@test.com")).Returns(account);
            _mockPasswordService.Setup(p => p.VerifyPassword(account, "wrong")).Returns(false);

            var result = _controller.Login(new LoginRequest { Email = "a@test.com", Password = "wrong" });

            Assert.IsType<UnauthorizedObjectResult>(result);
            _mockJwtService.Verify(j => j.GenerateToken(It.IsAny<Account>()), Times.Never);
        }

        [Fact]
        public void Login_NullRequest_ReturnsBadRequest()
        {
            Assert.IsType<BadRequestObjectResult>(_controller.Login(null!));
        }

        [Fact]
        public void Login_WhenRepositoryThrows_Returns500()
        {
            _mockRepository.Setup(r => r.GetByEmail(It.IsAny<string>()))
                           .Throws(new Exception("DB down"));

            var result = _controller.Login(new LoginRequest { Email = "a@test.com", Password = "x" });

            Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
        }
    }
}
