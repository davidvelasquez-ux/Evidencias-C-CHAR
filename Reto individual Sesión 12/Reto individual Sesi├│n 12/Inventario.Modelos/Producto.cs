using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Inventario.Modelos;

public class Producto
{

    public string Codigo { get; private set; }
    public string Nombre { get; private set; }
    public decimal Precio { get; private set; }
    public int Stock { get; private set; }

    // Relación uno a muchos: una Categoria tiene muchos Producto (la FK es opcional)
    public int? CategoriaId { get; private set; }

    [JsonIgnore]
    public Categoria? Categoria { get; private set; }

    // Texto para mostrar en la grilla
    [NotMapped, JsonIgnore]
    public string NombreCategoria => Categoria?.Nombre ?? "Sin categoría";

    public Producto(string codigo, string nombre, decimal precio, int stock, int? categoriaId = null)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("El código no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío.");
        if (precio <= 0)
            throw new ArgumentException("El precio debe ser mayor que cero.");
        if (stock < 0)
            throw new ArgumentException("El stock no puede ser negativo.");

        Codigo = codigo.Trim().ToUpper();
        Nombre = nombre.Trim();
        Precio = precio;
        Stock = stock;
        CategoriaId = categoriaId;
    }

    // El stock solo cambia por estos dos métodos.
    public void AgregarStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");

        Stock += cantidad;
    }

    public void Vender(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");

        if (cantidad > Stock)
            throw new StockInsuficienteException(Nombre, Stock);

        Stock -= cantidad;
    }
}
