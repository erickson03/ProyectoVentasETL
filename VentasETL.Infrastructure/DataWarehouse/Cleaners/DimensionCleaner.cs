using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Cleaners
{
    public class DimensionCleaner : IDimensionCleaner
    {
        private readonly string _connectionString;
        private readonly ILogger<DimensionCleaner> _logger;
        private static bool _isCleaning = false;   // Singleton manual para evitar doble ejecución

        public DimensionCleaner(IConfiguration config, ILogger<DimensionCleaner> logger)
        {
            _connectionString = config.GetConnectionString("DataWarehouseConnection")
                ?? throw new Exception("No se encontró la cadena DataWarehouseConnection.");

            _logger = logger;
        }

        public async Task CleanAsync(CancellationToken cancellationToken = default)
        {
            if (_isCleaning)
            {
                _logger.LogWarning("El proceso de limpieza ya está en ejecución. Evitando segunda ejecución.");
                return;
            }

            _isCleaning = true;

            try
            {
                _logger.LogInformation("=== Iniciando limpieza de dimensiones (DW) ===");

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync(cancellationToken);

                // Orden correcto (Fact primero, luego dimensiones)
                var commands = new List<string>
                {
                    // 1. FACT TABLE (primero por FKs)
                    "DELETE FROM Fact.FactSales",

                    // 2. DIMENSIONES que dependen de otras
                    "DELETE FROM Dimension.DimCustomer",
                    "DELETE FROM Dimension.DimProduct",
                    "DELETE FROM Dimension.DimStore",

                    // 3. DIMENSIONES base
                    "DELETE FROM Dimension.DimSeller",
                    "DELETE FROM Dimension.DimChannel",
                    "DELETE FROM Dimension.DimCurrency",
                    "DELETE FROM Dimension.DimSource",
                    "DELETE FROM Dimension.DimGeography",

                    // 4. DimDate NO se borra (solo si se desea regenerar)
                    // "DELETE FROM Dimension.DimDate"
                };

                foreach (var sql in commands)
                {
                    using var cmd = new SqlCommand(sql, connection);
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                _logger.LogInformation("=== Limpieza finalizada correctamente ===");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al limpiar dimensiones del Data Warehouse.");
                throw;
            }
            finally
            {
                _isCleaning = false;
            }
        }
    }
}
