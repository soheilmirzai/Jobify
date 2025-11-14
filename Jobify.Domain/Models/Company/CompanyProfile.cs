using Jobify.Domain.Models.Job;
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
        public int Id { get; set; } 

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        public string? CompanyName { get; set; } 


        public int? EstablishedYear { get; set; } 

        [MaxLength(300)]
        public string? Location { get; set; } 

        [MaxLength(200)]
        public string? BusinessArea { get; set; }  

        [MaxLength(50)]
        public string? EmployeeCount { get; set; } 
        [MaxLength(200)]
        public string? Website { get; set; }  

        [MaxLength(300)]
        public string? LogoUrl { get; set; } 

        [MaxLength(150)]
        public string? CEOName { get; set; }  

        [MaxLength(500)]
        public string? UsedTechnologies { get; set; }  


        [MaxLength(800)]
        public string? Description { get; set; }

        public virtual User User { get; set; }

        public ICollection<JobPost> JobPosts { get; set; }

    }
}
