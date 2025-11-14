using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.ViewModels.Company
{
    public class CompanyProfileEditViewModel
    {
        public string CompanyName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? NewPassword { get; set; }
        public int? EstablishedYear { get; set; }
        public string? Location { get; set; }
        public string? BusinessArea { get; set; }
        public string? EmployeeCount { get; set; }
        public string? FullName { get; set; }

        public string? Website { get; set; }
        public string? CEOName { get; set; }
        public string? UsedTechnologies { get; set; }
        public string? Description { get; set; }

        public IFormFile? LogoFile { get; set; }  // 👈 اضافه شد


    }
}
