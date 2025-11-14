using Jobify.Domain.Models.Company;
using Jobify.Domain.Models.Job;
using Jobify.Domain.Models.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.InfraData.Context
{
    public class JobifyContext : DbContext
    {
        public JobifyContext(DbContextOptions<JobifyContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<CompanyProfile> CompanyProfiles { get; set; }
        public DbSet<JobPost> JobPosts { get; set; }
        public DbSet<JobCategory> JobCategories { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<JobPostSkill> JobPostSkills { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.CompanyProfile)            
                .WithOne(cp => cp.User)                 
                .HasForeignKey<CompanyProfile>(cp => cp.UserId) 
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<JobPost>()
    .HasOne(j => j.Company)
    .WithMany(c => c.JobPosts)
    .HasForeignKey(j => j.CompanyId)
    .OnDelete(DeleteBehavior.Restrict); 

        }

    }
}
