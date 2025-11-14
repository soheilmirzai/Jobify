using Jobify.Domain.Models.Company;
using Jobify.Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.Models.Job
{
    public class JobPost
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public int CategoryId { get; set; }
        public JobCategory Category { get; set; }

        public EmploymentType EmploymentType { get; set; } 
        public int CityId { get; set; }
        public City City { get; set; }

        public string SalaryRange { get; set; } 
        public GenderRequirement GenderRequirement { get; set; } 
        public MilitaryStatus MilitaryStatus { get; set; } 

        public int MinExperience { get; set; } 
        public string MinEducation { get; set; } 

        public string JobDescription { get; set; }

        public ICollection<JobPostSkill> JobPostSkills { get; set; }

        public JobPostStatus Status { get; set; } 
        public DateTime CreatedAt { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int CompanyId { get; set; }
        public CompanyProfile Company { get; set; }
    }
    public enum JobPostStatus
    {
        UnderReview,    // در حال بررسی
        Approved,       // تایید شده
        Rejected        // رد شده
    }

    public enum EmploymentType
    {
        FullTime,   // تمام وقت
        PartTime,   // پاره وقت
        Remote      // دورکاری
    }
    public enum GenderRequirement
    {
        Male,       // مرد
        Female,     // زن
        Both        // هر دو
    }
    public enum MilitaryStatus
    {
        Conscription, // مشمول
        Exempted,     // معاف
        Completed,    // انجام شده
    }


}
