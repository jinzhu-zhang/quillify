using System.Net.NetworkInformation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using QuillifyEdu.Pages.Model;

namespace QuillifyEdu.Pages
{
    public class NoteModel : PageModel
    {
        private readonly Notes _context;
        private readonly UserManager<IdentityUser> _userManager;

        [BindProperty]
        public Notes TextAreaContent { get; set; }

        public NoteModel(UserManager<IdentityUser> userManager, Notes context)
        {
            _userManager = userManager;
            _context = context;
        }

    }
}