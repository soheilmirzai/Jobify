using Jobify.Application.Interfaces;
using Jobify.Domain.Interfaces;
using Jobify.Domain.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _repository;

        public AdminService(IAdminRepository repository)
        {
            _repository = repository;
        }
        public async Task<JobPostFilterViewModel> GetFilteredJobPostsAsync(JobPostFilterViewModel filter)
        {
            return await _repository.FilterJobPostsAsync(filter);
        }
    }
}
