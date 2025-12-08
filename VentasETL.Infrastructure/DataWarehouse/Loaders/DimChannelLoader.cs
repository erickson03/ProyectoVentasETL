using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Loaders
{
    public class DimChannelLoader : IDimensionLoader
    {
        private readonly string _dwConnectionString;
        private readonly ILogger<DimChannelLoader> _logger;

        public DimChannelLoader(
            IConfiguration config,
            ILogger<DimChannelLoader> logger)
        {
            _dwConnectionString = config.GetConnectionString("DataWarehouseConnection")
                ?? throw new Exception("No se encontró DataWarehouseConnection.");

            _logger = logger;
        }

        public async Task LoadAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando carga de Dimension.DimChannel...");

                using var connection = new SqlConnection(_dwConnectionString);
                await connection.OpenAsync(cancellationToken);

                var channels = new List<(string Code, string Name)>
                {
                    ("CSV", "CSV Import"),
                    ("API", "API Import"),
                    ("ONLINE", "Online Store"),
                    ("STORE", "Physical Store"),
                    ("PHONE", "Phone Orders"),
                    ("APP", "Mobile App"),
                    ("MARKET", "Marketplace")
                };

                foreach (var ch in channels)
                {
                    var sql = @"
                        INSERT INTO Dimension.DimChannel (ChannelCode, ChannelName)
                        VALUES (@Code, @Name)
                    ";

                    using var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@Code", ch.Code);
                    cmd.Parameters.AddWithValue("@Name", ch.Name);

                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                _logger.LogInformation("DimChannel cargado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar DimChannel.");
                throw;
            }
        }
    }
}
