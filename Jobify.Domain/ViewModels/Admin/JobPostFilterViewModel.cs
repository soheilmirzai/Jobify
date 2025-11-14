using Jobify.Domain.ViewModels.Paging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.ViewModels.Admin
{
    public class JobPostFilterViewModel : BasePaging<JobPostDetailViewModel>
    {
        [Display(Name = "عنوان شغلی")]
        public string? Title { get; set; }

        [Display(Name = "نام شرکت")]
        public string? CompanyName { get; set; }

        [Display(Name = "دسته بندی")]
        public int? CategoryId { get; set; }

        [Display(Name = "وضعیت")]
        public string? Status { get; set; } // Approved, UnderReview, Rejected
    }

}
