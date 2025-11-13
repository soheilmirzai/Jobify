using Jobify.Domain.Models.Job;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.ViewModels.Company
{
    public enum CreateJobPostResult
    {
        Success,
        InvalidInput,
        Error
    }

    public class CreateJobPostViewModel
    {
        public string Title { get; set; }
        public string JobDescription { get; set; }

        public int CategoryId { get; set; }
        public int CityId { get; set; }

        public string SalaryRange { get; set; }

        public EmploymentType EmploymentType { get; set; }
        public GenderRequirement GenderRequirement { get; set; }
        public MilitaryStatus MilitaryStatus { get; set; }

        public int MinExperience { get; set; }
        public string MinEducation { get; set; }

        public List<string> Skills { get; set; } = new();

        // این فیلد از توکن لاگین استخراج می‌شود
        public int UserId { get; set; }
    }

}
