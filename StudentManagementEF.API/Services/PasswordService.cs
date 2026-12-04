using Microsoft.AspNetCore.Identity;
using StudentManagementEF.Models;

namespace StudentManagementEF.Services
{
    public interface IPasswordService
    {
        string HashPassword(Account account, string password);
        bool VerifyPassword(Account account, string password);
    }

    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<Account> _hasher = new();

        public string HashPassword(Account account, string password)
        {
            return _hasher.HashPassword(account, password);
        }

        public bool VerifyPassword(Account account, string password)
        {
            var result = _hasher.VerifyHashedPassword(account, account.PasswordHash, password);
            return result != PasswordVerificationResult.Failed;
        }
    }
}
