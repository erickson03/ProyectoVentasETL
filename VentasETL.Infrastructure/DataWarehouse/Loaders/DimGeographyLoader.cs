using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Loaders
{
    public class DimGeographyLoader : IDimensionLoader
    {
        private readonly string _dwConnectionString;
        private readonly ILogger<DimGeographyLoader> _logger;
        private readonly IConfiguration _config;

        public DimGeographyLoader(
            IConfiguration config,
            ILogger<DimGeographyLoader> logger)
        {
            _config = config;
            _logger = logger;

            _dwConnectionString = config.GetConnectionString("DataWarehouseConnection")
                ?? throw new Exception("No se encontró la cadena DataWarehouseConnection.");
        }

        public async Task LoadAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando carga de Dimension.DimGeography...");

                var basePath = _config["CsvSettings:BasePath"];
                var customersFile = _config["CsvSettings:CustomersFile"];

                if (string.IsNullOrWhiteSpace(basePath))
                    throw new Exception("CsvSettings:BasePath no está definido.");

                if (string.IsNullOrWhiteSpace(customersFile))
                    throw new Exception("CsvSettings:CustomersFile no está definido.");

                var customersCsvPath = Path.Combine(basePath, customersFile);

                if (!File.Exists(customersCsvPath))
                    throw new FileNotFoundException($"No se encontró el archivo {customersCsvPath}");

                _logger.LogInformation("Leyendo archivo: {Path}", customersCsvPath);

                var locations = new HashSet<(string Country, string Region, string City)>();

                using (var reader = new StreamReader(customersCsvPath))
                using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    MissingFieldFound = null,
                    HeaderValidated = null
                }))
                {
                    var records = csv.GetRecords<dynamic>().ToList();

                    foreach (var r in records)
                    {
                        string country = r.Country ?? "Unknown";
                        string city = r.City ?? "Unknown";

                        // tu CSV no tiene Region
                        string region = "";

                        locations.Add((country.Trim(), region.Trim(), city.Trim()));
                    }
                }

                _logger.LogInformation("Se detectaron {Count} ubicaciones únicas para DimGeography.", locations.Count);

                using var connection = new SqlConnection(_dwConnectionString);
                await connection.OpenAsync(cancellationToken);

                foreach (var loc in locations)
                {
                    var sql = @"
                        INSERT INTO Dimension.DimGeography (Country, Region, City)
                        VALUES (@Country, @Region, @City);
                    ";

                    using var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@Country", loc.Country);
                    cmd.Parameters.AddWithValue("@Region",
                        string.IsNullOrWhiteSpace(loc.Region) ? DBNull.Value : loc.Region);
                    cmd.Parameters.AddWithValue("@City",
                        string.IsNullOrWhiteSpace(loc.City) ? DBNull.Value : loc.City);

                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                _logger.LogInformation("DimGeography cargado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar DimGeography.");
                throw;
            }
        }
    }
}
