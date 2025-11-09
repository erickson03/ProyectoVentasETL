namespace VentasETL.Domain.Models
{
    public record Venta
    {
        public string IdVenta { get; init; } = "";
        public string Producto { get; init; } = "";
        public int Cantidad { get; init; }
        public decimal PrecioUnitario { get; init; }
        public DateTime FechaVenta { get; init; }
        public string Fuente { get; init; } = "";
    }
}
