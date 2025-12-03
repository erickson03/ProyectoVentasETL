namespace VentasETL.Domain.DataWarehouse.Entities
{
    /// <summary>
    /// Dimensión de productos con histórico (SCD Tipo 2).
    /// </summary>
    public class DimProduct
    {
        public int ProductKey { get; set; }        // PK Identity

        // Id de la fuente operacional (ProductID en products.csv)
        public string ProductCode { get; set; } = null!;

        public string ProductName { get; set; } = null!;
        public string? Category { get; set; }
        public string? Subcategory { get; set; }
        public string? Brand { get; set; }

        public decimal? ListPrice { get; set; }

        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public bool IsCurrent { get; set; }

        public int? SourceKey { get; set; }        // FK a DimSource
    }
}
