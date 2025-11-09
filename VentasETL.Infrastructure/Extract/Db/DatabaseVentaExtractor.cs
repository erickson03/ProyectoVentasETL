using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VentasETL.Domain.Extract.Contracts;
using VentasETL.Domain.Models;

namespace VentasETL.Infrastructure.Extract.Db
{
    public sealed class DatabaseVentaExtractor : IExtractor<Venta>
    {
        private readonly IConfiguration _config;
        private readonly ILogger<DatabaseVentaExtractor> _logger;

        public DatabaseVentaExtractor(IConfiguration config, ILogger<DatabaseVentaExtractor> logger)
        {
            _config = config;
            _logger = logger;
        }

        public string SourceName => "database";

        public async Task<IReadOnlyList<Venta>> ExtractAsync(CancellationToken ct = default)
        {
            var connectionString = _config.GetConnectionString("VentasConnection");
            var ventas = new List<Venta>();

            try
            {
                _logger.LogInformation("Extrayendo datos desde la base de datos de ventas...");

                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync(ct);

                string query = "SELECT IdVenta, Producto, Cantidad, PrecioUnitario, FechaVenta FROM Ventas";
                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync(ct);

                while (await reader.ReadAsync(ct))
                {
                    ventas.Add(new Venta
                    {
                        IdVenta = reader.GetString(0),
                        Producto = reader.GetString(1),
                        Cantidad = reader.GetInt32(2),
                        PrecioUnitario = reader.GetDecimal(3),
                        FechaVenta = reader.GetDateTime(4),
                        Fuente = "Base de Datos"
                    });
                }

                _logger.LogInformation("Ventas extraídas: {Count}", ventas.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error durante la extracción desde la base de datos");
            }

            return ventas;
        }
    }
}
