using Jobify.Application.Interfaces;
using Jobify.Domain.Interfaces;
using Jobify.Domain.Models.Company;
using Jobify.Domain.Models.Users;
using Jobify.Domain.ViewModels.User;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repository;
        private readonly IConfiguration _configuration;


        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _repository = userRepository;
            _configuration = configuration;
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

                // 1️⃣ ایجاد کاربر جدید
                var user = new User
                {
                    CompanyName = model.CompanyName.Trim(),
                    Email = model.Email.Trim().ToLower(),
                    PasswordHash = HashPassword(model.Password)
                };

                var createdUser = await _repository.CreateUserAsync(user);
                if (createdUser is null)
                    return RegisterUserResult.Error;

                // 2️⃣ ایجاد پروفایل شرکت خالی برای کاربر جدید
                var companyProfile = new CompanyProfile
                {
                    UserId = createdUser.Id,
                    // فیلدها خالی می‌مانند تا بعداً کاربر خودش پر کند
                    EstablishedYear = null,
                    Location = null,
                    BusinessArea = null,
                    EmployeeCount = null,
                    Website = null,
                    LogoUrl = null,
                    CEOName = null,
                    UsedTechnologies = null
                };

                await _repository.CreateCompanyProfileAsync(companyProfile);

                // 3️⃣ ثبت موفق
                return RegisterUserResult.Success;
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

        public async Task<AuthResult> LoginAsync(LoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
                return new AuthResult { Success = false, Error = "ایمیل یا رمز عبور خالی است" };

            var user = await _repository.GetByEmailAsync(model.Email);
            if (user == null)
                return new AuthResult { Success = false, Error = "کاربری با این ایمیل پیدا نشد" };

            var hashedPassword = HashPassword(model.Password);
            if (user.PasswordHash != hashedPassword)
                return new AuthResult { Success = false, Error = "رمز عبور اشتباه است" };

            // ایجاد JWT
            var token = GenerateJwtToken(user);

            return new AuthResult { Success = true, Token = token };
        }

        private string GenerateJwtToken(User user)
        {
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.CompanyName)
            }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }


    }
}
