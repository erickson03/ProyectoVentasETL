namespace VentasETL.Domain.DataWarehouse.Entities
{
    /// <summary>
    /// Dimensión geográfica: país, región y ciudad.
    /// </summary>
    public class DimGeography
    {
        public int GeoKey { get; set; }            // PK Identity
        public string Country { get; set; } = null!;
        public string? Region { get; set; }
        public string? City { get; set; }
    }
}
