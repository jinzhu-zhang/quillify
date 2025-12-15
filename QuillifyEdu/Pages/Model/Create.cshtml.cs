using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuillifyEdu.Data;
using QuillifyEdu.Pages.Model;

namespace QuillifyEdu.Model
{
    public class CreateModel : PageModel
    {
        private readonly QuillifyEdu.Data.ApplicationDbContext _context;

        private readonly UserManager<IdentityUser> _userManager;


        public CreateModel(QuillifyEdu.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public DefaultNote DefaultNote { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.DefaultNote.Add(DefaultNote);
            await _context.SaveChangesAsync();

            return RedirectToPage("./DefaultHome");
        }
    }
}
