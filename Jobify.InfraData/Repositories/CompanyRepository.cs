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
            existingProfile.CompanyName = updatedProfile.CompanyName;
            _context.CompanyProfiles.Update(existingProfile);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateUserAsync(User updatedUser)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == updatedUser.Id);
            if (existingUser == null)
                return false;

            existingUser.FullName = updatedUser.FullName;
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
        public async Task<CompanyProfile?> GetCompanyByUserIdAsync(int userId)
        {
            // استفاده از EF Core برای دریافت پروفایل شرکت
            return await _context.CompanyProfiles
                .Include(c => c.JobPosts) // در صورت نیاز می‌توانید آگهی‌ها را هم Include کنید
                .FirstOrDefaultAsync(c => c.UserId == userId);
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

        public async Task<JobPost?> GetJobPostByIdAsync(int id)
        {
            return await _context.JobPosts
                .Include(jp => jp.JobPostSkills)
                .Include(jp => jp.Category)
                .Include(jp => jp.City)
                .FirstOrDefaultAsync(jp => jp.Id == id);
        }

        public async Task<bool> IsJobPostOwnerAsync(int jobPostId, int userId)
        {
            return await _context.JobPosts
                .AnyAsync(jp => jp.Id == jobPostId && jp.UserId == userId);
        }

        public async Task<JobPost?> UpdateJobPostAsync(JobPost jobPost)
        {
            var existingJobPost = await _context.JobPosts
                .Include(jp => jp.JobPostSkills)
                .FirstOrDefaultAsync(jp => jp.Id == jobPost.Id);

            if (existingJobPost == null)
                return null;

            existingJobPost.Title = jobPost.Title;
            existingJobPost.JobDescription = jobPost.JobDescription;
            existingJobPost.CategoryId = jobPost.CategoryId;
            existingJobPost.CityId = jobPost.CityId;
            existingJobPost.SalaryRange = jobPost.SalaryRange;
            existingJobPost.EmploymentType = jobPost.EmploymentType;
            existingJobPost.GenderRequirement = jobPost.GenderRequirement;
            existingJobPost.MilitaryStatus = jobPost.MilitaryStatus;
            existingJobPost.MinExperience = jobPost.MinExperience;
            existingJobPost.MinEducation = jobPost.MinEducation;
            

            existingJobPost.JobPostSkills.Clear();
            foreach (var skill in jobPost.JobPostSkills)
            {
                existingJobPost.JobPostSkills.Add(new JobPostSkill
                {
                    SkillName = skill.SkillName,
                    JobPostId = existingJobPost.Id
                });
            }

            await _context.SaveChangesAsync();
            return existingJobPost;
        }

        public async Task<bool> DeleteJobPostAsync(int jobPostId)
        {
            var jobPost = await _context.JobPosts
                .FirstOrDefaultAsync(jp => jp.Id == jobPostId);

            if (jobPost == null)
                return false;

            _context.JobPosts.Remove(jobPost);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
