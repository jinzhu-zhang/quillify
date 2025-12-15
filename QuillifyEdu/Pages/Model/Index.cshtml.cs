using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using QuillifyEdu.Data;
using QuillifyEdu.Pages.Model;

namespace QuillifyEdu.Model
{
    public class IndexModel : PageModel
    {
        private readonly QuillifyEdu.Data.ApplicationDbContext _context;

        public IndexModel(QuillifyEdu.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<DefaultNote> DefaultNote { get;set; } = default!;

        public async Task OnGetAsync()
        {
            DefaultNote = await _context.DefaultNote.ToListAsync();
        }
    }
}
