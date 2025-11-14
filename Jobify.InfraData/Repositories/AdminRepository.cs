using Jobify.Domain.Interfaces;
using Jobify.Domain.Models.Job;
using Jobify.Domain.ViewModels.Admin;
using Jobify.InfraData.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.InfraData.Repositories
{
   public  class AdminRepository : IAdminRepository
    {
        private readonly JobifyContext _context;

        public AdminRepository(JobifyContext context)
        {
            _context = context;
        }

        // بازگرداندن query پایه شامل navigationها
        public IQueryable<JobPost> GetAllJobPosts()
        {
            return _context.JobPosts
                .Include(j => j.Category)
                .Include(j => j.City)
                .Include(j => j.Company); // توجه: اسم navigation مطابق با مدل شما باشد
        }

        // فیلتر و صفحه‌بندی
        public async Task<JobPostFilterViewModel> FilterJobPostsAsync(JobPostFilterViewModel filter)
        {
            var query = GetAllJobPosts().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Title))
                query = query.Where(j => EF.Functions.Like(j.Title, $"%{filter.Title}%"));

            if (!string.IsNullOrWhiteSpace(filter.CompanyName))
                query = query.Where(j => j.Company != null && EF.Functions.Like(j.Company.CompanyName, $"%{filter.CompanyName}%"));

            if (filter.CategoryId.HasValue)
                query = query.Where(j => j.CategoryId == filter.CategoryId.Value);

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                if (Enum.TryParse<JobPostStatus>(filter.Status, out var statusEnum))
                {
                    query = query.Where(j => j.Status == statusEnum);
                }
            }


            filter.TotalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(j => j.CreatedAt)
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(j => new JobPostDetailViewModel
                {
                    Id = j.Id,
                    Title = j.Title,
                    CategoryName = j.Category != null ? j.Category.Name : null,
                    CityName = j.City != null ? j.City.Name : null,
                    SalaryRange = j.SalaryRange,
                    EmploymentType = j.EmploymentType.ToString(),
                    Status = j.Status.ToString(),
                    CreatedAt = j.CreatedAt,
                    CompanyName = j.Company != null ? j.Company.CompanyName : null,
                    CompanyLogoUrl = j.Company != null ? j.Company.LogoUrl : null
                })
                .ToListAsync();

            filter.Items = items;
            return filter;
        }

    }
}
