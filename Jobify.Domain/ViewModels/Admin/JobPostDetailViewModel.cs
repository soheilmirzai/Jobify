using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.ViewModels.Admin
{
    public class JobPostDetailViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? CategoryName { get; set; }
        public string? CityName { get; set; }
        public string? SalaryRange { get; set; }
        public string EmploymentType { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        // اطلاعات شرکت
        public string? CompanyName { get; set; }
        public string? CompanyLogoUrl { get; set; }
    }

}
