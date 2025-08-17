using Microsoft.EntityFrameworkCore;
using Tarea_5.Models;

namespace Tarea_5.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Planta> Plantas { get; set; }
    }
}
