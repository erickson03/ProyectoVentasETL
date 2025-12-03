namespace VentasETL.Domain.DataWarehouse.Entities
{
    /// <summary>
    /// Dimensión de monedas usadas en las transacciones.
    /// </summary>
    public class DimCurrency
    {
        public int CurrencyKey { get; set; }       // PK Identity

        public string CurrencyCode { get; set; } = null!;  // Ej.: "USD"
        public string CurrencyName { get; set; } = null!;  // Ej.: "US Dollar"
        public string? Symbol { get; set; }                 // Ej.: "$"
    }
}
