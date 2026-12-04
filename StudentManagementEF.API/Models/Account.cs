using System.ComponentModel.DataAnnotations;

namespace StudentManagementEF.Models
{
    public class Account
    {
        public int AccountId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime DOB { get; set; }

        [Required, StringLength(20)]
        public string Designation { get; set; } = string.Empty;   // Student | Teacher

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}
