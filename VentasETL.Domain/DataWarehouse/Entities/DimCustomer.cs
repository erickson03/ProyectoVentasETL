namespace VentasETL.Domain.DataWarehouse.Entities
{
    /// <summary>
    /// Dimensión de clientes con manejo histórico (SCD Tipo 2).
    /// </summary>
    public class DimCustomer
    {
        public int CustomerKey { get; set; }       // PK Identity

        // Id de la fuente operacional (customers.csv)
        public string CustomerIdExt { get; set; } = null!;

        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

        /// <summary>
        /// Segmento de cliente (opcional por ahora).
        /// </summary>
        public string? Segment { get; set; }

        public int? GeoKey { get; set; }           // FK a DimGeography

        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public bool IsCurrent { get; set; }

        public int? SourceKey { get; set; }        // FK a DimSource
    }
}
