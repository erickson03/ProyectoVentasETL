namespace VentasETL.Domain.DataWarehouse.Entities
{
    /// <summary>
    /// Canales de venta (Online, Tienda física, Marketplace, etc.).
    /// </summary>
    public class DimChannel
    {
        public int ChannelKey { get; set; }        // PK Identity

        public string ChannelCode { get; set; } = null!;
        public string ChannelName { get; set; } = null!;
    }
}
