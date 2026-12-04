using StudentManagementEF.Models;

namespace StudentManagementEF.Data
{
    public interface IAccountRepository
    {
        bool EmailExists(string email);
        Account? GetByEmail(string email);
        Account Add(Account account);
    }
}
