using Jobify.Domain.Interfaces;
using Jobify.Domain.Models.Company;
using Jobify.InfraData.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.InfraData.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly JobifyContext _context;

        public CompanyRepository(JobifyContext context)
        {
            _context = context;
        }

        public async Task<CompanyProfile?> GetCompanyProfileByUserIdAsync(int userId)
        {
            return await _context.CompanyProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }
}
