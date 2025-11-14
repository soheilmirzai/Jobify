using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.InfraData.Context
{
    public class JobifyContextFactory : IDesignTimeDbContextFactory<JobifyContext>
    {
        public JobifyContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<JobifyContext>();
            optionsBuilder.UseSqlServer("Server=.;Database=JobifyDb2;Trusted_Connection=True;TrustServerCertificate=True");

            return new JobifyContext(optionsBuilder.Options);
        }
    }
}
