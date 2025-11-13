using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.ViewModels.Job
{
    public class JobPostSkill
    {
        public int Id { get; set; }  
        public JobPost JobPost { get; set; }

        public string SkillName { get; set; }  
    }
}
