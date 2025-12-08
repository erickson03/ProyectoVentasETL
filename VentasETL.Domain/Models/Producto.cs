namespace VentasETL.Domain.Models
{
    public sealed record Producto
    {
        public int ProductID { get; init; }
        public string ProductCode { get; init; } = "";    
        public string ProductName { get; init; } = "";
        public string Category { get; init; } = "";
        public decimal Price { get; init; }
        public int Stock { get; init; }
        public string Source { get; init; } = "CSV";
    }
}
