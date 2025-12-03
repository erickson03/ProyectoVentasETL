namespace VentasETL.Domain.DataWarehouse.Contracts
{
    public interface IDimensionCleaner
    {
        Task CleanAsync(CancellationToken cancellationToken = default);
    }
}
