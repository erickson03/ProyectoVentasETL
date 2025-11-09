namespace VentasApi.Models
{
    public class Venta
    {
        public string IdVenta { get; set; } = "";
        public string Producto { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public DateTime FechaVenta { get; set; }
        public string Fuente { get; set; } = "API";
    }
}
