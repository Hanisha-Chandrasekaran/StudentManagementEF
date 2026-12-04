using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using StudentManagementEF.Models;
using StudentManagementEF.Services;

namespace StudentManagementEF.Tests
{
    public class ServicesTests
    {
        [Fact]
        public void PasswordService_HashesAndVerifiesPassword()
        {
            var service = new PasswordService();
            var account = new Account { Email = "a@test.com" };

            account.PasswordHash = service.HashPassword(account, "Password@123");

            Assert.NotEqual("Password@123", account.PasswordHash);   // never stored as plain text
            Assert.True(service.VerifyPassword(account, "Password@123"));
            Assert.False(service.VerifyPassword(account, "WrongPassword"));
        }

        [Fact]
        public void JwtService_GeneratesTokenContainingRoleAndName()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "unit-test-secret-key-that-is-at-least-32-characters-long",
                    ["Jwt:Issuer"] = "TestIssuer",
                    ["Jwt:Audience"] = "TestAudience",
                    ["Jwt:ExpiryMinutes"] = "30"
                })
                .Build();

            var service = new JwtService(config);
            var account = new Account { AccountId = 7, Name = "Mrs. Rao", Email = "rao@test.com", Designation = "Teacher" };

            var tokenString = service.GenerateToken(account);
            var token = new JwtSecurityTokenHandler().ReadJwtToken(tokenString);

            Assert.Equal("TestIssuer", token.Issuer);
            Assert.Contains(token.Claims, c => c.Type == "role" && c.Value == "Teacher");
            Assert.Contains(token.Claims, c => c.Type == "name" && c.Value == "Mrs. Rao");
            Assert.True(token.ValidTo > DateTime.UtcNow);
        }
    }
}
