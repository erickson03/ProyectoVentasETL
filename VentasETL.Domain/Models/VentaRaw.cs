namespace VentasETL.Domain.Models
{
    public class VentaRaw
    {
        public string IdVenta { get; set; } = "";
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public int ProductId { get; set; }
        public string Producto { get; set; } = "";
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaVenta { get; set; }
        public string Status { get; set; } = "";
        public string Fuente { get; set; } = "API";
    }
}
