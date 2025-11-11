using Jobify.Application.Interfaces;
using Jobify.Domain.Interfaces;
using Jobify.Domain.Models.Users;
using Jobify.Domain.ViewModels.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repository;

        public AuthService(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<RegisterUserResult> RegisterAsync(RegisterViewModel model)
        {
            if (model == null ||
                string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.Password) ||
                string.IsNullOrWhiteSpace(model.CompanyName))
            {
                return RegisterUserResult.InvalidInput;
            }

            try
            {
                if (await _repository.IsEmailExist(model.Email))
                    return RegisterUserResult.EmailExists;

                var user = new User
                {
                    CompanyName = model.CompanyName.Trim(),
                    Email = model.Email.Trim().ToLower(),
                    PasswordHash = HashPassword(model.Password)
                };

                var created = await _repository.CreateUserAsync(user);
                return created is null
                    ? RegisterUserResult.Error
                    : RegisterUserResult.Success;
            }
            catch
            {
                return RegisterUserResult.Error;
            }
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }
    }
}
