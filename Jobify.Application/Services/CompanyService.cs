using Jobify.Application.Interfaces;
using Jobify.Domain.Interfaces;
using Jobify.Domain.Models.Job;
using Jobify.Domain.ViewModels.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Application.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IUserRepository _userRepository;

        public CompanyService(ICompanyRepository companyRepository, IUserRepository userRepository)
        {
            _companyRepository = companyRepository;
            _userRepository = userRepository;
        }

        public async Task<CompanyProfileViewModel?> GetProfileByUserIdAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null) return null;

            var profile = await _companyRepository.GetCompanyProfileByUserIdAsync(userId);
            if (profile == null) return null;

            return new CompanyProfileViewModel
            {
                FullName=user.FullName,
                CompanyName = profile.CompanyName,
                EstablishedYear = profile.EstablishedYear,
                Location = profile.Location,
                BusinessArea = profile.BusinessArea,
                EmployeeCount = profile.EmployeeCount,
                Website = profile.Website,
                LogoUrl = profile.LogoUrl,
                CEOName = profile.CEOName,
                UsedTechnologies = profile.UsedTechnologies,
                Email = user.Email,
                Description =profile.Description,
            };
        }


        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }

        public async Task<bool> UpdateProfileAsync(int userId, CompanyProfileEditViewModel model)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null) return false;

            var profile = await _companyRepository.GetCompanyProfileByUserIdAsync(userId);
            if (profile == null) return false;

            // --- به‌روزرسانی اطلاعات کاربر ---
            user.FullName = model.FullName.Trim();
            user.Email = model.Email.Trim().ToLower();
            if (!string.IsNullOrEmpty(model.NewPassword))
                user.PasswordHash = HashPassword(model.NewPassword);

            await _userRepository.UpdateUserAsync(user);

            // --- به‌روزرسانی اطلاعات شرکت ---
            profile.CompanyName = model.CompanyName;
            profile.EstablishedYear = model.EstablishedYear;
            profile.Location = model.Location;
            profile.BusinessArea = model.BusinessArea;
            profile.EmployeeCount = model.EmployeeCount;
            profile.Website = model.Website;
            profile.CEOName = model.CEOName;
            profile.UsedTechnologies = model.UsedTechnologies;
            profile.Description = model.Description;


            // --- آپلود لوگو جدید در صورت وجود ---
            if (model.LogoFile != null && model.LogoFile.Length > 0)
            {
                // مسیر ذخیره‌سازی
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "logos");
                if (!Directory.Exists(uploadsPath))
                    Directory.CreateDirectory(uploadsPath);

                // حذف لوگوی قدیمی در صورت وجود
                if (!string.IsNullOrEmpty(profile.LogoUrl))
                {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", profile.LogoUrl.TrimStart('/'));
                    if (File.Exists(oldFilePath))
                        File.Delete(oldFilePath);
                }

                // ذخیره فایل جدید
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.LogoFile.FileName)}";
                var filePath = Path.Combine(uploadsPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.LogoFile.CopyToAsync(stream);
                }

                // تنظیم آدرس جدید در پایگاه داده
                profile.LogoUrl = $"/uploads/logos/{fileName}";
            }

            await _companyRepository.UpdateCompanyProfileAsync(profile);
            return true;
        }
        public async Task<IEnumerable<JobCategory>> GetAllJobCategoriesAsync()
        {
            return await _companyRepository.GetAllCategoriesAsync();
        }

        public async Task<IEnumerable<City>> GetAllCitiesAsync()
        {
            return await _companyRepository.GetAllCitiesAsync();
        }
        public async Task<JobPost?> CreateJobPostAsync(CreateJobPostViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Title) || string.IsNullOrWhiteSpace(model.JobDescription))
                return null;

            var company = await _companyRepository.GetCompanyByUserIdAsync(model.UserId);
            if (company == null)
                return null; 

            // ساخت آگهی جدید
            var jobPost = new JobPost
            {
                Title = model.Title.Trim(),
                JobDescription = model.JobDescription.Trim(),
                CategoryId = model.CategoryId,
                CityId = model.CityId,
                SalaryRange = model.SalaryRange,
                EmploymentType = model.EmploymentType,
                GenderRequirement = model.GenderRequirement,
                MilitaryStatus = model.MilitaryStatus,
                MinExperience = model.MinExperience,
                MinEducation = model.MinEducation,
                Status = JobPostStatus.UnderReview,
                CreatedAt = DateTime.UtcNow,
                UserId = model.UserId,
                CompanyId = company.Id, // 🔹 ارتباط با شرکت
                JobPostSkills = model.Skills
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => new JobPostSkill { SkillName = s.Trim() })
                    .ToList()
            };

            // ذخیره در دیتابیس
            return await _companyRepository.CreateJobPostAsync(jobPost);
        }



        public async Task<List<JobPostViewModel>> GetCompanyJobPostsAsync(int userId)
        {
            var jobs = await _companyRepository.GetCompanyJobPostsAsync(userId);

            return jobs.Select(j => new JobPostViewModel
            {
                Id = j.Id,
                Title = j.Title,
                CategoryName = j.Category?.Name,
                CityName = j.City?.Name,
                SalaryRange = j.SalaryRange,
                EmploymentType = j.EmploymentType.ToString(),
                Status = j.Status.ToString(),
                CreatedAt = j.CreatedAt
            })
            .ToList();
        }

        public async Task<JobPost?> GetJobPostByIdAsync(int id)
        {
            return await _companyRepository.GetJobPostByIdAsync(id);
        }

        public async Task<bool> IsJobPostOwnerAsync(int jobPostId, int userId)
        {
            return await _companyRepository.IsJobPostOwnerAsync(jobPostId, userId);
        }

        public async Task<JobPost?> UpdateJobPostAsync(EditJobPostViewModel model)
        {
            // بررسی مالکیت آگهی
            if (!await _companyRepository.IsJobPostOwnerAsync(model.Id, model.UserId))
                return null;

            var jobPost = new JobPost
            {
                Id = model.Id,
                Title = model.Title.Trim(),
                JobDescription = model.JobDescription.Trim(),
                CategoryId = model.CategoryId,
                CityId = model.CityId,
                SalaryRange = model.SalaryRange,
                EmploymentType = model.EmploymentType,
                GenderRequirement = model.GenderRequirement,
                MilitaryStatus = model.MilitaryStatus,
                MinExperience = model.MinExperience,
                MinEducation = model.MinEducation,
                JobPostSkills = model.Skills.Select(s => new JobPostSkill { SkillName = s.Trim() }).ToList()
            };

            return await _companyRepository.UpdateJobPostAsync(jobPost);
        }

        public async Task<bool> DeleteJobPostAsync(int jobPostId)
        {
            return await _companyRepository.DeleteJobPostAsync(jobPostId);
        }

    }
}
