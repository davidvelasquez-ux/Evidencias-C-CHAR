using Inventario.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Datos;

public class RepositorioEf : IRepositorioProductos
{
    private readonly string _ruta;

    public RepositorioEf() : this("inventario.db") { }

    public RepositorioEf(string ruta)
    {
        _ruta = ruta;
        using InventarioContext db = Crear();
        db.Database.EnsureCreated();   // crea la base de datos y las categorías iniciales si no existen
    }

    // Un contexto corto por operación: así no queda nada abierto entre llamadas
    private InventarioContext Crear() => new(_ruta);

    public List<Producto> ObtenerTodos()
    {
        using InventarioContext db = Crear();
        return db.Productos.AsNoTracking().Include(p => p.Categoria).ToList();
    }

    public Producto? BuscarPorCodigo(string codigo)
    {
        string clave = Normalizar(codigo);
        using InventarioContext db = Crear();
        return db.Productos.AsNoTracking().Include(p => p.Categoria)
            .FirstOrDefault(p => p.Codigo == clave);
    }

    public void Agregar(Producto producto)
    {
        using InventarioContext db = Crear();
        db.Productos.Add(producto);
        db.SaveChanges();
    }

    public void Actualizar(Producto producto)
    {
        string clave = Normalizar(producto.Codigo);
        using InventarioContext db = Crear();
        db.Productos.Where(p => p.Codigo == clave).ExecuteUpdate(s => s
            .SetProperty(p => p.Nombre, producto.Nombre)
            .SetProperty(p => p.Precio, producto.Precio)
            .SetProperty(p => p.Stock, producto.Stock)
            .SetProperty(p => p.CategoriaId, producto.CategoriaId));
    }

    public void Eliminar(string codigo)
    {
        string clave = Normalizar(codigo);
        using InventarioContext db = Crear();
        db.Productos.Where(p => p.Codigo == clave).ExecuteDelete();
    }

    public List<Categoria> ObtenerCategorias()
    {
        using InventarioContext db = Crear();
        return db.Categorias.AsNoTracking().OrderBy(c => c.Nombre).ToList();
    }

    // Producto guarda el código en mayúsculas y sin espacios
    private static string Normalizar(string codigo) => codigo.Trim().ToUpper();
}
