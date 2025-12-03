using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Loaders
{
    public class DimStoreLoader : IDimensionLoader
    {
        private readonly string _dwConnectionString;
        private readonly ILogger<DimStoreLoader> _logger;

        public DimStoreLoader(
            IConfiguration config,
            ILogger<DimStoreLoader> logger)
        {
            _dwConnectionString = config.GetConnectionString("DataWarehouseConnection")
                ?? throw new Exception("No se encontró DataWarehouseConnection.");

            _logger = logger;
        }

        public async Task LoadAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando carga de Dimension.DimStore...");

                using var connection = new SqlConnection(_dwConnectionString);
                await connection.OpenAsync(cancellationToken);

                var stores = new List<(string Code, string Name)>
                {
                    ("ST001", "Tienda Central"),
                    ("ST002", "Sucursal Norte"),
                    ("ST003", "Sucursal Sur"),
                    ("ST004", "Sucursal Este"),
                    ("ST005", "Sucursal Oeste")
                };

                foreach (var st in stores)
                {
                    var sql = @"
                        INSERT INTO Dimension.DimStore (StoreCode, StoreName, GeoKey)
                        VALUES (@Code, @Name, NULL)
                    ";

                    using var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@Code", st.Code);
                    cmd.Parameters.AddWithValue("@Name", st.Name);

                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                _logger.LogInformation("DimStore cargado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar DimStore.");
                throw;
            }
        }
    }
}
