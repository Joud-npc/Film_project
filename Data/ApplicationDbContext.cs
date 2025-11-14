using Microsoft.EntityFrameworkCore;
using Films_project.Models;

namespace Films_project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Film> Films { get; set; }
    }
}