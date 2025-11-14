using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jobify.Domain.ViewModels.Paging
{
    public class BasePaging<T>
    {
        public int PageIndex { get; set; } = 1; // شماره صفحه جاری
        public int PageSize { get; set; } = 10; // تعداد آیتم در هر صفحه
        public int TotalCount { get; set; } // کل آیتم‌ها
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public List<T> Items { get; set; } = new();
    }

}
