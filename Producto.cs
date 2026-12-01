namespace InventarioProductos
{
    // ==================== MODELO ====================
    // Esta clase se convierte en la tabla dbo.Productos de la base de datos
    public class Productos
    {
        public int id { get; set; }
        public string Producto { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}
