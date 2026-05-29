using System;

namespace PolFactur.Clases
{
    public class Factura
    {
        public int IdFactura { get; set; }
        public int IdCliente { get; set; }
        public string Cliente { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public bool Activo { get; set; }
        public string NumeroFactura { get; set; }
        public string Estado { get; set; }
    }
}