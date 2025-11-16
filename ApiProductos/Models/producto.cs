namespace ApiProductos.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int Stock { get; set; }

        // ✅ Propiedad para relacionar con el restaurante
        public int IdRestaurante { get; set; }
    }
}


















