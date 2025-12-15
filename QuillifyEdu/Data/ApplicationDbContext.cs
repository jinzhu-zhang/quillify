using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuillifyEdu.Pages.Model;

namespace QuillifyEdu.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Notes> Notes { get; set; } = default!;
        public DbSet<DefaultNote> DefaultNote { get; set; } = default!;
    }
}
