using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using QuillifyEdu.Data;
using QuillifyEdu.Pages.Model;

namespace QuillifyEdu.Pages.NotesData
{
    public class DetailsModel : PageModel
    {
        private readonly QuillifyEdu.Data.ApplicationDbContext _context;

        public DetailsModel(QuillifyEdu.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Notes Notes { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var notes = await _context.Notes.FirstOrDefaultAsync(m => m.Id == id);
            if (notes == null)
            {
                return NotFound();
            }
            else
            {
                Notes = notes;
            }
            return Page();
        }
    }
}
