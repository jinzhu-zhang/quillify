using System.ComponentModel.DataAnnotations;
using System;

namespace QuillifyEdu.Pages.Model
{
    public class Notes
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public string? Titlebox1 { get; set; }
        public string? textbox2 { get; set; }
        public string? textbox3 { get; set; }
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }
        public string? TextAreaContent { get; set; }
        public decimal? Price { get; set; }



    }
}