namespace PolFactur.Clases
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public int IdProveedor { get; set; }
        public string Proveedor { get; set; }
        public string NombreProducto { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; }
        public bool Activo { get; set; }
    }
}