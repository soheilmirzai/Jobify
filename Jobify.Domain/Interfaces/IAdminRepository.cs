using Jobify.Domain.Models.Job;
using Jobify.Domain.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.Interfaces
{
    public interface IAdminRepository
    {
         IQueryable<JobPost> GetAllJobPosts();
        
        

      Task<JobPostFilterViewModel> FilterJobPostsAsync(JobPostFilterViewModel filter);
        
          
    }
}
