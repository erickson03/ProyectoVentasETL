namespace VentasETL.Domain.DataWarehouse.Entities
{
    /// <summary>
    /// Dimensión de vendedores / agentes comerciales.
    /// </summary>
    public class DimSeller
    {
        public int SellerKey { get; set; }         // PK Identity

        public string SellerCode { get; set; } = null!;
        public string SellerName { get; set; } = null!;
        public string? Region { get; set; }
    }
}
