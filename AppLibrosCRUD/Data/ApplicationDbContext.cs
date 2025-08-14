
using AppLibrosCRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace AppLibrosCRUD.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        // Colocamos cada uno de los modelos
        public DbSet<Libro> Libro {get;set;}
    }
}
