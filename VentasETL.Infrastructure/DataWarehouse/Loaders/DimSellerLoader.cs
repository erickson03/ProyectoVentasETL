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

                // Vendedores preconfigurados
                var sellers = new List<(string Code, string Name, string Region)>
                {
                    ("SL001", "Juan Pérez", "Norte"),
                    ("SL002", "María López", "Sur"),
                    ("SL003", "Carlos Gómez", "Este"),
                    ("SL004", "Ana Rodríguez", "Oeste")
                };

                foreach (var s in sellers)
                {
                    // Evitar duplicados por SellerCode
                    var existsSql = @"
                        SELECT COUNT(*)
                        FROM Dimension.DimSeller
                        WHERE SellerCode = @Code;
                    ";

                    using var existsCmd = new SqlCommand(existsSql, connection);
                    existsCmd.Parameters.AddWithValue("@Code", s.Code);

                    int exists = Convert.ToInt32(await existsCmd.ExecuteScalarAsync(cancellationToken));
                    if (exists > 0)
                    {
                        _logger.LogInformation("Seller {Code} ya existe, se omite.", s.Code);
                        continue;
                    }

                    // Insert simple (sin SCD2)
                    var insertSql = @"
                        INSERT INTO Dimension.DimSeller
                        (SellerCode, SellerName, Region)
                        VALUES (@Code, @Name, @Region);
                    ";

                    using var insertCmd = new SqlCommand(insertSql, connection);
                    insertCmd.Parameters.AddWithValue("@Code", s.Code);
                    insertCmd.Parameters.AddWithValue("@Name", s.Name);
                    insertCmd.Parameters.AddWithValue("@Region", (object?)s.Region ?? DBNull.Value);

                    await insertCmd.ExecuteNonQueryAsync(cancellationToken);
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
