using Jobify.Domain.Interfaces;
using Jobify.Domain.Models.Company;
using Jobify.Domain.Models.Job;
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
    public class CompanyRepository : ICompanyRepository
    {
        private readonly JobifyContext _context;

        public CompanyRepository(JobifyContext context)
        {
            _context = context;
        }

        public async Task<CompanyProfile?> GetCompanyProfileByUserIdAsync(int userId)
        {
            return await _context.CompanyProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<bool> UpdateCompanyProfileAsync(CompanyProfile updatedProfile)
        {
            var existingProfile = await _context.CompanyProfiles.FirstOrDefaultAsync(c => c.UserId == updatedProfile.UserId);
            if (existingProfile == null)
                return false;

            existingProfile.EstablishedYear = updatedProfile.EstablishedYear;
            existingProfile.Location = updatedProfile.Location;
            existingProfile.BusinessArea = updatedProfile.BusinessArea;
            existingProfile.EmployeeCount = updatedProfile.EmployeeCount;
            existingProfile.Website = updatedProfile.Website;
            existingProfile.LogoUrl = updatedProfile.LogoUrl;
            existingProfile.CEOName = updatedProfile.CEOName;
            existingProfile.UsedTechnologies = updatedProfile.UsedTechnologies;
            existingProfile.Description = updatedProfile.Description;

            _context.CompanyProfiles.Update(existingProfile);
            await _context.SaveChangesAsync();
            return true;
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

        public async Task<JobPost> CreateJobPostAsync(JobPost jobPost)
        {
            await _context.JobPosts.AddAsync(jobPost);
            await _context.SaveChangesAsync();
            return jobPost;
        }

        public async Task<IEnumerable<JobCategory>> GetAllCategoriesAsync()
        {
            return await _context.JobCategories.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<City>> GetAllCitiesAsync()
        {
            return await _context.Cities.AsNoTracking().ToListAsync();
        }

        public async Task<List<JobPost>> GetCompanyJobPostsAsync(int userId)
        {
            return await _context.JobPosts
                .Include(j => j.Category)
                .Include(j => j.City)
                .Where(j => j.UserId == userId)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }
    }
}
