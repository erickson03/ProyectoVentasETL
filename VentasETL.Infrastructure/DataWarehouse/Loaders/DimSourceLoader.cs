using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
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

                // Lista de orígenes oficiales
                var sources = new List<(string SystemName, string Detail)>
                {
                    ("CSV", "Archivos CSV cargados desde /data"),
                    ("API", "Servicio externo de ventas/ordenes/productos"),
                    ("OperationalDB", "Base de datos operacional externa")
                };

                foreach (var src in sources)
                {
                    // Verificar si ya existe (evitar duplicados)
                    var existsSql = @"
                        SELECT COUNT(*) 
                        FROM Dimension.DimSource 
                        WHERE SystemName = @Name
                    ";

                    using (var existsCmd = new SqlCommand(existsSql, connection))
                    {
                        existsCmd.Parameters.AddWithValue("@Name", src.SystemName);
                        int count = Convert.ToInt32(await existsCmd.ExecuteScalarAsync(cancellationToken));

                        if (count > 0)
                            continue; // Ya existe → no volver a insertar
                    }

                    // Insert seguro
                    var insertSql = @"
                        INSERT INTO Dimension.DimSource (SystemName, Detail)
                        VALUES (@Name, @Detail)
                    ";

                    using var cmd = new SqlCommand(insertSql, connection);
                    cmd.Parameters.AddWithValue("@Name", src.SystemName);
                    cmd.Parameters.AddWithValue("@Detail", (object?)src.Detail ?? DBNull.Value);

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
