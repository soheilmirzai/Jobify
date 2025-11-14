using Jobify.Domain.Models.Job;
using Jobify.Domain.ViewModels.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Application.Interfaces
{
    public interface ICompanyService
    {
        Task<CompanyProfileViewModel?> GetProfileByUserIdAsync(int userId);
        Task<bool> UpdateProfileAsync(int userId, CompanyProfileEditViewModel model);

         Task<JobPost?> CreateJobPostAsync(CreateJobPostViewModel model);
        Task<IEnumerable<JobCategory>> GetAllJobCategoriesAsync();

        Task<List<JobPostViewModel>> GetCompanyJobPostsAsync(int userId);

        Task<IEnumerable<City>> GetAllCitiesAsync();
        Task<JobPost?> GetJobPostByIdAsync(int id);
        Task<JobPost?> UpdateJobPostAsync(EditJobPostViewModel model);
        Task<bool> IsJobPostOwnerAsync(int jobPostId, int userId);
        Task<bool> DeleteJobPostAsync(int jobPostId);
    }
}
