namespace VentasETL.Domain.DataWarehouse.Entities
{
    /// <summary>
    /// Catálogo de orígenes de datos integrados al Data Warehouse.
    /// Ej.: CSV, API REST, BD externa, etc.
    /// </summary>
    public class DimSource
    {
        public int SourceKey { get; set; }          // PK Identity
        public string SystemName { get; set; } = null!;
        public string? Detail { get; set; }
    }
}
