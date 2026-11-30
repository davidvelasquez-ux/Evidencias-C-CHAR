using Inventario.Modelos;

namespace Inventario.Escritorio;

public partial class FormProducto : Form
{
    // Producto nuevo o producto con los datos editados; las validaciones salen de Producto
    public Producto? ProductoCreado { get; private set; }

    // Constructor vacío para el diseñador de Visual Studio
    public FormProducto() => InitializeComponent();

    // Modo agregar: hay que elegir una categoría de la lista
    public FormProducto(List<Categoria> categorias) : this()
    {
        cboCategoria.DataSource = categorias;
        cboCategoria.DisplayMember = nameof(Categoria.Nombre);
        cboCategoria.SelectedIndex = -1;   // empieza sin elegir
    }

    // Modo editar: el código y el stock no se cambian aquí
    public FormProducto(Producto productoExistente, List<Categoria> categorias) : this(categorias)
    {
        Text = "Editar producto";
        cboCategoria.SelectedItem = categorias.FirstOrDefault(c => c.Id == productoExistente.CategoriaId);
        txtCodigo.Text = productoExistente.Codigo;
        txtNombre.Text = productoExistente.Nombre;
        nudPrecio.Value = productoExistente.Precio;
        nudStock.Value = productoExistente.Stock;

        txtCodigo.Enabled = false;
        nudStock.Enabled = false;   // el stock solo cambia con Vender y Agregar stock
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        errorProvider1.Clear();

        if (cboCategoria.SelectedItem is not Categoria categoria)
        {
            errorProvider1.SetError(cboCategoria, "Elige una categoría.");
            return;
        }

        try
        {
            ProductoCreado = new Producto(txtCodigo.Text, txtNombre.Text, nudPrecio.Value, (int)nudStock.Value, categoria.Id);
            DialogResult = DialogResult.OK;   // cierra la ventanilla: ¡aprobado!
        }
        catch (ArgumentException ex)
        {
            errorProvider1.SetError(btnGuardar, ex.Message);
        }
    }
}
