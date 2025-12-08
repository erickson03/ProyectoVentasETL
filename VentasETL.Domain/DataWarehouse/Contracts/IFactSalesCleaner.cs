namespace VentasETL.Domain.DataWarehouse.Contracts
{
    public interface IFactSalesCleaner
    {
        Task ClearAsync(CancellationToken cancellationToken = default);
    }
}
    