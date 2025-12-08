using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Cleaners
{
    public class FactSalesCleaner : IFactSalesCleaner
    {
        private readonly string _connection;
        private readonly ILogger<FactSalesCleaner> _logger;

        public FactSalesCleaner(IConfiguration cfg, ILogger<FactSalesCleaner> logger)
        {
            _connection = cfg.GetConnectionString("DWConnection")
                ?? throw new Exception("Missing DWConnection in appsettings.json");
            _logger = logger;
        }

        public async Task ClearAsync(CancellationToken cancellationToken = default)
        {
            const string sql = "TRUNCATE TABLE [Fact].[FactSales];";

            using var con = new SqlConnection(_connection);
            await con.OpenAsync(cancellationToken);

            using var cmd = new SqlCommand(sql, con);
            await cmd.ExecuteNonQueryAsync(cancellationToken);

            _logger.LogInformation("FactSales limpiada correctamente.");
        }
    }
}
