using System.Collections.Generic;
using System.Threading;
using Microsoft.EntityFrameworkCore;

namespace Grafica_Usuarios.Models.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }

    
}
