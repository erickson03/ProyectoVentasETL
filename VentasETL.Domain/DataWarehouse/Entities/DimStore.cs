namespace VentasETL.Domain.DataWarehouse.Entities
{
    /// <summary>
    /// Dimensión de sucursales / puntos de venta.
    /// </summary>
    public class DimStore
    {
        public int StoreKey { get; set; }          // PK Identity

        public string StoreCode { get; set; } = null!;
        public string StoreName { get; set; } = null!;

        public int? GeoKey { get; set; }           // FK a DimGeography
    }
}
