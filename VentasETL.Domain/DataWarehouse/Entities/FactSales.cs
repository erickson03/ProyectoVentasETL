namespace VentasETL.Domain.DataWarehouse.Entities
{
    /// <summary>
    /// Tabla de hechos de ventas. 
    /// Subtotal y TotalAmt se calculan en la BD (columnas calculadas).
    /// </summary>
    public class FactSales
    {
        public long FactId { get; set; }           // PK Identity

        public int DateKey { get; set; }
        public int ProductKey { get; set; }
        public int CustomerKey { get; set; }

        public int? GeoKey { get; set; }
        public int? StoreKey { get; set; }
        public int? SellerKey { get; set; }
        public int? ChannelKey { get; set; }
        public int? CurrencyKey { get; set; }
        public int? SourceKey { get; set; }

        public string InvoiceId { get; set; } = null!;
        public int InvoiceLineNo { get; set; }

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmt { get; set; }
        public decimal? TaxAmt { get; set; }

        // Columnas calculadas en SQL Server 
        public decimal Subtotal { get; set; }
        public decimal TotalAmt { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
