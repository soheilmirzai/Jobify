using Jobify.Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.Models.Company
{
    public class CompanyProfile
    {
        [Key]
        public int Id { get; set; }  // کلید اصلی جدول

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }  // کلید خارجی به جدول User (یک به یک)

        public int? EstablishedYear { get; set; }  // سال تأسیس (اختیاری)

        [MaxLength(300)]
        public string? Location { get; set; }  // موقعیت (اختیاری)

        [MaxLength(200)]
        public string? BusinessArea { get; set; }  // حوزه فعالیت (اختیاری)

        [MaxLength(50)]
        public string? EmployeeCount { get; set; }  // تعداد کارکنان (اختیاری)

        [MaxLength(200)]
        public string? Website { get; set; }  // وب‌سایت (اختیاری)

        [MaxLength(300)]
        public string? LogoUrl { get; set; }  // لوگوی شرکت (اختیاری)

        [MaxLength(150)]
        public string? CEOName { get; set; }  // مدیرعامل (اختیاری)

        [MaxLength(500)]
        public string? UsedTechnologies { get; set; }  // فناوری‌های مورد استفاده (اختیاری)


        [MaxLength(800)]
        public string? Description { get; set; }

        // Navigation property
        public virtual User User { get; set; }
    }
}
