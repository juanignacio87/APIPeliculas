using APIPeliculas.Models;
using Microsoft.EntityFrameworkCore;

namespace APIPeliculas.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) :base (options)
        {
            
        }

        //Acá se pasan todas las entidades(Modelos)

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Pelicula> Pelicula { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
    }
}
