using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace QuillifyEdu.Pages
{
    public class NotesHomeModel : PageModel
    {
        public bool hasData = false;
        public string message = "";
        public void OnGet()
        {

        }

        public void OnPost() 
        {
            hasData = true;
            message = Request.Form["message"];
        }
    }
}
