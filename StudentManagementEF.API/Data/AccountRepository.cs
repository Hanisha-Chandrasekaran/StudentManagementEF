using Microsoft.EntityFrameworkCore;
using StudentManagementEF.Models;

namespace StudentManagementEF.Data
{
    public class AccountRepository : IAccountRepository
    {
        private readonly AppDbContext _context;

        public AccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public bool EmailExists(string email)
        {
            return _context.Accounts.Any(a => a.Email == email);
        }

        public Account? GetByEmail(string email)
        {
            return _context.Accounts
                .AsNoTracking()
                .FirstOrDefault(a => a.Email == email);
        }

        public Account Add(Account account)
        {
            _context.Accounts.Add(account);
            _context.SaveChanges();
            return account;
        }
    }
}
