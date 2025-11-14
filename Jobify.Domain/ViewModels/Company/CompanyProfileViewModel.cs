using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.ViewModels.Company
{
    public class CompanyProfileViewModel
    {
        public string? Description { get; set; }
        public string? FullName { get; set; }

        public string? CompanyName { get; set; }
        public int? EstablishedYear { get; set; }
        public string? Location { get; set; }
        public string? BusinessArea { get; set; }
        public string? EmployeeCount { get; set; }
        public string? Website { get; set; }
        public string? LogoUrl { get; set; }
        public string? CEOName { get; set; }
        public string? UsedTechnologies { get; set; }
        public string? Email { get; set; }
    }
}
