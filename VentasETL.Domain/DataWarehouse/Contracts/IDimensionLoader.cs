namespace VentasETL.Domain.DataWarehouse.Contracts
{
    public interface IDimensionLoader
    {
        /// <summary>
        /// Carga una dimensión específica del DW.
        /// </summary>
        Task LoadAsync(CancellationToken cancellationToken = default);
    }
}
