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

                // Lista de tiendas predefinidas
                var stores = new List<(string Code, string Name, string Country, string Region, string City)>
                {
                    ("ST001", "Tienda Central", "Dominican Republic", "", "Santo Domingo"),
                    ("ST002", "Sucursal Norte",  "Dominican Republic", "", "Santiago"),
                    ("ST003", "Sucursal Sur",    "Dominican Republic", "", "Baní"),
                    ("ST004", "Sucursal Este",   "Dominican Republic", "", "La Romana"),
                    ("ST005", "Sucursal Oeste",  "Dominican Republic", "", "San Cristóbal")
                };

                foreach (var st in stores)
                {
                    // 1) Verificar si ya existe (sin IsCurrent!)
                    var existsSql = @"
                        SELECT COUNT(*) 
                        FROM Dimension.DimStore 
                        WHERE StoreCode = @Code;
                    ";

                    using (var existsCmd = new SqlCommand(existsSql, connection))
                    {
                        existsCmd.Parameters.AddWithValue("@Code", st.Code);

                        int exists = Convert.ToInt32(await existsCmd.ExecuteScalarAsync(cancellationToken));
                        if (exists > 0)
                        {
                            _logger.LogInformation("Store {Code} ya existe → se omite.", st.Code);
                            continue;
                        }
                    }

                    // 2) Obtener GeoKey opcional
                    int? geoKey = await GetGeographyKeyAsync(connection, st.Country, st.Region, st.City);

                    // 3) INSERT real (sin columnas SCD2)
                    var insertSql = @"
                        INSERT INTO Dimension.DimStore 
                        (StoreCode, StoreName, GeoKey)
                        VALUES (@Code, @Name, @GeoKey);
                    ";

                    using var cmd = new SqlCommand(insertSql, connection);
                    cmd.Parameters.AddWithValue("@Code", st.Code);
                    cmd.Parameters.AddWithValue("@Name", st.Name);
                    cmd.Parameters.AddWithValue("@GeoKey", (object?)geoKey ?? DBNull.Value);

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

        private async Task<int?> GetGeographyKeyAsync(SqlConnection connection, string country, string region, string city)
        {
            var sql = @"
                SELECT GeoKey 
                FROM Dimension.DimGeography
                WHERE Country = @Country
                  AND ISNULL(Region,'') = ISNULL(@Region,'')
                  AND ISNULL(City,'') = ISNULL(@City,'')
            ";

            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Country", country ?? "");
            cmd.Parameters.AddWithValue("@Region", region ?? "");
            cmd.Parameters.AddWithValue("@City", city ?? "");

            var result = await cmd.ExecuteScalarAsync();
            return result == null ? null : Convert.ToInt32(result);
        }
    }
}
