using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Loaders
{
    public class DimSellerLoader : IDimensionLoader
    {
        private readonly string _dwConnectionString;
        private readonly ILogger<DimSellerLoader> _logger;

        public DimSellerLoader(
            IConfiguration config,
            ILogger<DimSellerLoader> logger)
        {
            _dwConnectionString = config.GetConnectionString("DataWarehouseConnection")
                ?? throw new Exception("No se encontró DataWarehouseConnection.");

            _logger = logger;
        }

        public async Task LoadAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando carga de Dimension.DimSeller...");

                using var connection = new SqlConnection(_dwConnectionString);
                await connection.OpenAsync(cancellationToken);

                var sellers = new List<(string Code, string Name, string Region)>
                {
                    ("SL001", "Juan Pérez", "Norte"),
                    ("SL002", "María López", "Sur"),
                    ("SL003", "Carlos Gómez", "Este"),
                    ("SL004", "Ana Rodríguez", "Oeste")
                };

                foreach (var sel in sellers)
                {
                    var sql = @"
                        INSERT INTO Dimension.DimSeller (SellerCode, SellerName, Region)
                        VALUES (@Code, @Name, @Region)
                    ";

                    using var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@Code", sel.Code);
                    cmd.Parameters.AddWithValue("@Name", sel.Name);
                    cmd.Parameters.AddWithValue("@Region", (object?)sel.Region ?? DBNull.Value);

                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                _logger.LogInformation("DimSeller cargado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar DimSeller.");
                throw;
            }
        }
    }
}
