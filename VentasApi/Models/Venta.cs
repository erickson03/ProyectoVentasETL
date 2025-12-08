namespace VentasApi.Models
{
    public class Venta
    {
        public string IdVenta { get; set; } = "";      // por ejemplo: "ORD-1-1"
        public int OrderId { get; set; }               // OrderID de orders.csv
        public int LineNumber { get; set; }            // línea dentro del pedido (1,2,3...)
        public int ProductId { get; set; }             // ProductID de products.csv
        public string Producto { get; set; } = "";     // ProductName
        public int CustomerId { get; set; }            // CustomerID de orders.csv
        public string CustomerName { get; set; } = ""; // FirstName + LastName
        public int Cantidad { get; set; }              // Quantity de order_details
        public decimal PrecioUnitario { get; set; }    // TotalPrice / Quantity
        public decimal Total { get; set; }             // TotalPrice
        public DateTime FechaVenta { get; set; }       // OrderDate de orders.csv
        public string Status { get; set; } = "";       // Status de orders.csv
        public string Fuente { get; set; } = "API";    // constante
    }
}
