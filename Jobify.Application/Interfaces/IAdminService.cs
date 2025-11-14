using Jobify.Domain.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Application.Interfaces
{
    public interface IAdminService
    {
       Task<JobPostFilterViewModel> GetFilteredJobPostsAsync(JobPostFilterViewModel filter);
        
    }
}
