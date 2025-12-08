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

        public static Dictionary<(string Country, string City), int> GeoKeyLookup
            = new Dictionary<(string, string), int>();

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
                _logger.LogInformation("Iniciando carga optimizada de DimGeography...");

                var basePath = _config["CsvSettings:BasePath"];
                var customersFile = _config["CsvSettings:CustomersFile"];

                if (string.IsNullOrWhiteSpace(basePath))
                    throw new Exception("CsvSettings:BasePath no está definido.");

                if (string.IsNullOrWhiteSpace(customersFile))
                    throw new Exception("CsvSettings:CustomersFile no está definido.");

                var csvPath = Path.Combine(basePath!, customersFile!);


                if (!File.Exists(csvPath))
                    throw new FileNotFoundException($"Archivo no encontrado: {csvPath}");

                // Leer CSV y extraer ubicaciones
                var locations = new HashSet<(string Country, string City)>();

                using (var reader = new StreamReader(csvPath))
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

                        locations.Add((country.Trim(), city.Trim()));
                    }
                }

                _logger.LogInformation("Ubicaciones únicas detectadas: {Count}", locations.Count);

                // Crear DataTable para TVP
                DataTable tvp = new DataTable();
                tvp.Columns.Add("Country", typeof(string));
                tvp.Columns.Add("Region", typeof(string));
                tvp.Columns.Add("City", typeof(string));

                foreach (var loc in locations)
                    tvp.Rows.Add(loc.Country, DBNull.Value, loc.City);

                using var connection = new SqlConnection(_dwConnectionString);
                await connection.OpenAsync(cancellationToken);

                // Insert masivo mediante TVP
                string sql = @"
                    DECLARE @tmp TABLE (GeoKey INT, Country NVARCHAR(200), City NVARCHAR(200));

                    INSERT INTO Dimension.DimGeography (Country, Region, City)
                    OUTPUT inserted.GeoKey, inserted.Country, inserted.City INTO @tmp
                    SELECT Country, Region, City
                    FROM @GeographyInput;

                    SELECT * FROM @tmp;
                ";

                using var cmd = new SqlCommand(sql, connection);
                var param = cmd.Parameters.AddWithValue("@GeographyInput", tvp);
                param.SqlDbType = SqlDbType.Structured;
                param.TypeName = "dbo.GeoTableType";  // Necesita un TVP creado

                var readerResult = await cmd.ExecuteReaderAsync();

                GeoKeyLookup.Clear();

                while (await readerResult.ReadAsync())
                {
                    int key = readerResult.GetInt32(0);
                    string country = readerResult.GetString(1);
                    string city = readerResult.GetString(2);

                    GeoKeyLookup[(country, city)] = key;
                }

                _logger.LogInformation("DimGeography cargado y mapeado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar DimGeography.");
                throw;
            }
        }
    }
}
