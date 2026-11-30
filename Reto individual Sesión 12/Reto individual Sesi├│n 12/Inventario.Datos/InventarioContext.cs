using Inventario.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Datos;

// Solo la capa Datos conoce el DbContext; los formularios nunca lo ven.
public class InventarioContext : DbContext
{
    private readonly string _ruta;

    public InventarioContext(string ruta = "inventario.db") => _ruta = ruta;

    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Categoria> Categorias => Set<Categoria>();

    protected override void OnConfiguring(DbContextOptionsBuilder opciones)
        => opciones.UseSqlite($"Data Source={_ruta}");

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Categoria>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Nombre).IsRequired().HasMaxLength(60);
            e.HasIndex(c => c.Nombre).IsUnique();

            // Categorías iniciales para poder elegir desde el primer uso
            e.HasData(
                new Categoria { Id = 1, Nombre = "General" },
                new Categoria { Id = 2, Nombre = "Electrónica" },
                new Categoria { Id = 3, Nombre = "Hogar" },
                new Categoria { Id = 4, Nombre = "Papelería" },
                new Categoria { Id = 5, Nombre = "Otros" });
        });

        modelo.Entity<Producto>(e =>
        {
            e.HasKey(p => p.Codigo);
            e.Property(p => p.Codigo).HasMaxLength(30);
            e.Property(p => p.Nombre).IsRequired().HasMaxLength(100);

            // Una categoría tiene muchos productos; si se borra la categoría, el producto queda sin categoría
            e.HasOne(p => p.Categoria)
             .WithMany(c => c.Productos)
             .HasForeignKey(p => p.CategoriaId)
             .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
