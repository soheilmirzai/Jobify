using Jobify.Domain.Interfaces;
using Jobify.Domain.Models.Company;
using Jobify.Domain.Models.Users;
using Jobify.InfraData.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.InfraData.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly JobifyContext _context;

        public UserRepository(JobifyContext context)
        {
            _context = context;
        }

        public async Task<bool> IsEmailExist(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<User?> CreateUserAsync(User user)
        {
            try
            {
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
                return user;
            }
            catch
            {
                return null;
            }
        }
        public async Task<bool> UpdateUserAsync(User updatedUser)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == updatedUser.Id);
            if (existingUser == null)
                return false;

            existingUser.CompanyName = updatedUser.CompanyName;
            existingUser.Email = updatedUser.Email;
            if (!string.IsNullOrWhiteSpace(updatedUser.PasswordHash))
                existingUser.PasswordHash = updatedUser.PasswordHash;

            _context.Users.Update(existingUser);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<CompanyProfile?> CreateCompanyProfileAsync(CompanyProfile profile)
        {
            try
            {
                await _context.CompanyProfiles.AddAsync(profile);
                await _context.SaveChangesAsync();
                return profile;
            }
            catch
            {
                return null;
            }
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .AsNoTracking()   
                .Include(u => u.CompanyProfile)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }
    }
}
