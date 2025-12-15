using System.ComponentModel.DataAnnotations;

namespace QuillifyEdu.Pages.Model
{
    public class DefaultNote
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public string? Titlebox1 { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }
        public string? textbox1 { get; set; }
        public decimal? Price { get; set; }
        public string? stickytext { get; set; }
        public string? backgroundtype { get; set; }
        public string? shared { get; set; }
    }
}
