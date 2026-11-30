using System.Text.Json.Serialization;

namespace Inventario.Modelos;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";

    // Lado "uno" de la relación uno a muchos
    [JsonIgnore]
    public List<Producto> Productos { get; set; } = [];

    // Para que un ComboBox muestre el nombre
    public override string ToString() => Nombre;
}
