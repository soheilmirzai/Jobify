using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.ViewModels.Job
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; } 

      

        public ICollection<JobPost> JobPosts { get; set; } 
    }

}
