using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuillifyEdu.Data;
using QuillifyEdu.Pages.Model;

namespace QuillifyEdu.Model
{
    public class EditModel : PageModel
    {
        private readonly QuillifyEdu.Data.ApplicationDbContext _context;

        public EditModel(QuillifyEdu.Data.ApplicationDbContext context)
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

            var defaultnote =  await _context.DefaultNote.FirstOrDefaultAsync(m => m.Id == id);
            if (defaultnote == null)
            {
                return NotFound();
            }
            DefaultNote = defaultnote;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(DefaultNote).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DefaultNoteExists(DefaultNote.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("/DefaultHome");
        }

        private bool DefaultNoteExists(int id)
        {
            return _context.DefaultNote.Any(e => e.Id == id);
        }
    }
}
