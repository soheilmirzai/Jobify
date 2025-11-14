using Jobify.Domain.Models.Company;
using Jobify.Domain.Models.Job;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.Interfaces
{
    public interface ICompanyRepository
    {
        Task<CompanyProfile?> GetCompanyProfileByUserIdAsync(int userId);
        Task<bool> UpdateCompanyProfileAsync(CompanyProfile profile);
        Task<JobPost> CreateJobPostAsync(JobPost jobPost);
        Task<IEnumerable<JobCategory>> GetAllCategoriesAsync();
        Task<IEnumerable<City>> GetAllCitiesAsync();
        Task<List<JobPost>> GetCompanyJobPostsAsync(int userId);
        Task<JobPost?> GetJobPostByIdAsync(int id);
        Task<JobPost?> UpdateJobPostAsync(JobPost jobPost);
        Task<bool> IsJobPostOwnerAsync(int jobPostId, int userId);
        Task<bool> DeleteJobPostAsync(int jobPostId);
        Task<CompanyProfile?> GetCompanyByUserIdAsync(int userId);
    }
}
