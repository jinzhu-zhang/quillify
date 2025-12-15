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
    public class DeleteModel : PageModel
    {
        private readonly QuillifyEdu.Data.ApplicationDbContext _context;

        public DeleteModel(QuillifyEdu.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DefaultNote DefaultNote { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var defaultnote = await _context.DefaultNote.FirstOrDefaultAsync(m => m.Id == id);

            if (defaultnote == null)
            {
                return NotFound();
            }
            else
            {
                DefaultNote = defaultnote;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var defaultnote = await _context.DefaultNote.FindAsync(id);
            if (defaultnote != null)
            {
                DefaultNote = defaultnote;
                _context.DefaultNote.Remove(DefaultNote);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
