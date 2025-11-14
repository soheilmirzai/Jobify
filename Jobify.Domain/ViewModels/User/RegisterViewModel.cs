using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.ViewModels.User
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "نام شرکت الزامی است")]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "ایمیل الزامی است")]
        [EmailAddress(ErrorMessage = "ایمیل معتبر نیست")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور الزامی است")]
        [MinLength(6, ErrorMessage = "رمز عبور باید حداقل ۶ کاراکتر باشد")]
        public string Password { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = "User"; // پیش‌فرض User
    }
    public enum RegisterUserResult
    {
        Success,
        EmailExists,
        InvalidInput,
        Error
    }
}
