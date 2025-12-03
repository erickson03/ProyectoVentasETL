namespace VentasETL.Domain.DataWarehouse.Contracts
{
    public interface IDimensionLoaderOrchestrator
    {
        Task RunAsync(CancellationToken cancellationToken = default);
    }
}
