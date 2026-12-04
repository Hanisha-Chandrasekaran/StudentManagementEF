using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementEF.Data;
using StudentManagementEF.Models;
using StudentManagementEF.Services;

namespace StudentManagementEF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository _repository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            IAccountRepository repository,
            IPasswordService passwordService,
            IJwtService jwtService,
            ILogger<AccountController> logger)
        {
            _repository = repository;
            _passwordService = passwordService;
            _jwtService = jwtService;
            _logger = logger;
        }

        // POST: api/account/register
        [HttpPost("register")]
        public IActionResult Register(RegisterRequest request)
        {
            if (request == null)
                return BadRequest("Registration data is required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (request.DOB.Date >= DateTime.Today)
                return BadRequest("Date of birth must be in the past.");

            var email = request.Email.Trim().ToLowerInvariant();

            try
            {
                if (_repository.EmailExists(email))
                    return Conflict("Email is already registered.");

                var account = new Account
                {
                    Name = request.Name.Trim(),
                    DOB = request.DOB,
                    Designation = request.Designation,
                    Email = email
                };

                account.PasswordHash = _passwordService.HashPassword(account, request.Password);

                _repository.Add(account);

                return Ok("Account registered successfully.");
            }
            catch (DbUpdateException)
            {
                // e.g. unique index on Email violated by a concurrent registration
                return Conflict("Email is already registered or the data is invalid.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during registration.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // POST: api/account/login
        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            if (request == null)
                return BadRequest("Login data is required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var email = request.Email.Trim().ToLowerInvariant();

            try
            {
                var account = _repository.GetByEmail(email);

                if (account == null || !_passwordService.VerifyPassword(account, request.Password))
                    return Unauthorized("Invalid email or password.");

                var token = _jwtService.GenerateToken(account);

                return Ok(new LoginResponse
                {
                    Message = "Login successful.",
                    Token = token,
                    Name = account.Name,
                    Designation = account.Designation
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
