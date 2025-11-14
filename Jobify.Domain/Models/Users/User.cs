using Jobify.Domain.Models.Company;
using Jobify.Domain.Models.Job;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.Models.Users
{
    public class User
    {

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "نام شرکت الزامی است")]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "ایمیل الزامی است")]
        [EmailAddress(ErrorMessage = "ایمیل معتبر نیست")]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual CompanyProfile? CompanyProfile { get; set; }

        public ICollection<JobPost> JobPosts { get; set; }

        public string Role { get; set; } // "Admin", "User", "CompanyUser"



    }
}
