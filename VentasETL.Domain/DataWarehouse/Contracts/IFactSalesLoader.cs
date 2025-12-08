using VentasETL.Domain.Models;

namespace VentasETL.Domain.DataWarehouse.Contracts
{
    public interface IFactSalesLoader
    {
        Task LoadAsync(IReadOnlyList<VentaRaw> ventas, CancellationToken cancellationToken = default);
    }
}
