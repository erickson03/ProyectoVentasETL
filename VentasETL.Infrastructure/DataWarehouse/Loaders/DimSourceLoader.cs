using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Loaders
{
    public class DimSourceLoader : IDimensionLoader
    {
        private readonly string _connectionString;
        private readonly ILogger<DimSourceLoader> _logger;

        public DimSourceLoader(IConfiguration config, ILogger<DimSourceLoader> logger)
        {
            _connectionString = config.GetConnectionString("DataWarehouseConnection")
                ?? throw new Exception("No se encontró la cadena DataWarehouseConnection.");

            _logger = logger;
        }

        public async Task LoadAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando carga de Dimension.DimSource...");

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync(cancellationToken);

                // Inserts principales de origen de datos
                var commands = new List<string>
                {
                    "INSERT INTO Dimension.DimSource (SystemName, Detail) VALUES ('CSV', 'Archivos CSV cargados desde /data')",
                    "INSERT INTO Dimension.DimSource (SystemName, Detail) VALUES ('API', 'Servicio externo de ventas, clientes o productos')",
                    "INSERT INTO Dimension.DimSource (SystemName, Detail) VALUES ('OperationalDB', 'Base de datos relacional externa')"
                };

                foreach (var sql in commands)
                {
                    using var cmd = new SqlCommand(sql, connection);
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                _logger.LogInformation("DimSource cargado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar DimSource.");
                throw;
            }
        }
    }
}
