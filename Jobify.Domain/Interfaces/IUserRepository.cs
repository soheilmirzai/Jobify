using Jobify.Domain.Models.Company;
using Jobify.Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> IsEmailExist(string email);
        Task<User?> CreateUserAsync(User user);
        Task<User?> GetByEmailAsync(string email);
        Task<CompanyProfile?> CreateCompanyProfileAsync(CompanyProfile profile);
        Task<User?> GetUserByIdAsync(int userId);
        Task<bool> UpdateUserAsync(User user);

    }
}
