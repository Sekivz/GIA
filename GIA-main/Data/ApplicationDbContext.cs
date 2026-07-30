using Microsoft.EntityFrameworkCore;
using GIA.Models;

namespace GIA.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Producto> Productos { get; set; } = null!;
        public DbSet<Venta> Ventas { get; set; } = null!;
        public DbSet<Despacho> Despachos { get; set; } = null!;
        public DbSet<Usuario> Usuarios { get; set; } = null!;
    }
}
