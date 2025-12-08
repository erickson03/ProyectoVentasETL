using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Loaders
{
    public class DimCustomerLoader : IDimensionLoader
    {
        private readonly string _dwConnectionString;
        private readonly ILogger<DimCustomerLoader> _logger;
        private readonly IConfiguration _config;

        public DimCustomerLoader(
            IConfiguration config,
            ILogger<DimCustomerLoader> logger)
        {
            _config = config;
            _logger = logger;

            _dwConnectionString = config.GetConnectionString("DataWarehouseConnection")
                ?? throw new Exception("No se encontró DataWarehouseConnection.");
        }

        public async Task LoadAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando carga de Dimension.DimCustomer...");

                // -----------------------------
                // VALIDACIÓN DE CONFIGURACIÓN
                // -----------------------------
                var basePath = _config["CsvSettings:BasePath"];
                var fileName = _config["CsvSettings:CustomersFile"];

                if (string.IsNullOrWhiteSpace(basePath))
                    throw new Exception("CsvSettings:BasePath no está definido.");

                if (string.IsNullOrWhiteSpace(fileName))
                    throw new Exception("CsvSettings:CustomersFile no está definido.");

                var customersCsvPath = Path.Combine(basePath!, fileName!);

                if (!File.Exists(customersCsvPath))
                    throw new FileNotFoundException($"No se encontró el archivo: {customersCsvPath}");

                // -----------------------------
                // LECTURA DEL CSV
                // -----------------------------
                List<dynamic> customers;

                var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null,
                    BadDataFound = null
                };

                using (var reader = new StreamReader(customersCsvPath))
                using (var csv = new CsvReader(reader, csvConfig))
                {
                    customers = csv.GetRecords<dynamic>().ToList();
                }

                _logger.LogInformation("Se encontraron {Count} registros de clientes.", customers.Count);

                // -----------------------------
                // INSERCIÓN EN DIMCUSTOMER
                // -----------------------------
                using var connection = new SqlConnection(_dwConnectionString);
                await connection.OpenAsync(cancellationToken);

                int sourceKey = await GetSourceKeyAsync(connection, "CSV");

                foreach (var c in customers)
                {
                    // Manejo seguro de dinámicos
                    string customerId = c.CustomerID ?? "0";
                    string firstName = c.FirstName ?? "";
                    string lastName = c.LastName ?? "";
                    string email = c.Email ?? "";
                    string phone = c.Phone ?? "";
                    string country = c.Country ?? "";
                    string city = c.City ?? "";
                    string region = ""; // tu CSV no tiene región

                    string fullName = $"{firstName} {lastName}".Trim();

                    int? geoKey = await GetGeographyKeyAsync(connection, country, region, city);

                    var sql = @"
                        INSERT INTO Dimension.DimCustomer 
                        (CustomerIdExt, FullName, Email, Phone, Segment, GeoKey,
                         ValidFrom, ValidTo, IsCurrent, SourceKey)
                        VALUES
                        (@CustomerIdExt, @FullName, @Email, @Phone, NULL, @GeoKey,
                         SYSDATETIME(), '9999-12-31', 1, @SourceKey)
                    ";

                    using var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@CustomerIdExt", customerId);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Email", (object?)email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Phone", (object?)phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@GeoKey", (object?)geoKey ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SourceKey", sourceKey);

                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                _logger.LogInformation("DimCustomer cargado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar DimCustomer.");
                throw;
            }
        }

        // ---------------------------------------------
        // LOOKUPS
        // ---------------------------------------------

        private async Task<int> GetSourceKeyAsync(SqlConnection connection, string systemName)
        {
            var sql = @"SELECT SourceKey FROM Dimension.DimSource WHERE SystemName = @Name";

            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Name", systemName);

            var result = await cmd.ExecuteScalarAsync();
            if (result == null)
                throw new Exception($"No se encontró SourceKey para {systemName}.");

            return Convert.ToInt32(result);
        }

        private async Task<int?> GetGeographyKeyAsync(SqlConnection connection, string country, string region, string city)
        {
            var sql = @"
                SELECT GeoKey 
                FROM Dimension.DimGeography
                WHERE 
                    Country = @Country AND
                    ISNULL(Region,'') = ISNULL(@Region,'') AND
                    ISNULL(City,'')   = ISNULL(@City,'')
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
