using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ContosoUniversity.Models;
using cf_ContosoUniversity.Data;

namespace cf_ContosoUniversity.Pages.Courses
{
    public class IndexModel : PageModel
    {
        private readonly cf_ContosoUniversity.Data.SchoolContext _context;

        public IndexModel(cf_ContosoUniversity.Data.SchoolContext context)
        {
            _context = context;
        }

        public IList<Course> Course { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Course = await _context.Course.ToListAsync();
        }
    }
}
