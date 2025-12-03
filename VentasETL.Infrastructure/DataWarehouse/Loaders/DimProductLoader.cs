using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Globalization;
using CsvHelper;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Loaders
{
    public class DimProductLoader : IDimensionLoader
    {
        private readonly string _dwConnectionString;
        private readonly ILogger<DimProductLoader> _logger;
        private readonly IConfiguration _config;

        public DimProductLoader(
            IConfiguration config,
            ILogger<DimProductLoader> logger)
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
                _logger.LogInformation("Iniciando carga de Dimension.DimProduct...");

                var basePath = _config["CsvSettings:BasePath"];
                var fileName = _config["CsvSettings:ProductsFile"];
                var productsCsvPath = Path.Combine(basePath!, fileName!);

                if (!File.Exists(productsCsvPath))
                    throw new FileNotFoundException($"No se encontró el archivo {productsCsvPath}");

                var products = new List<dynamic>();

                using (var reader = new StreamReader(productsCsvPath))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    products = csv.GetRecords<dynamic>().ToList();
                }

                _logger.LogInformation($"Se encontraron {products.Count} productos en el CSV.");

                using var connection = new SqlConnection(_dwConnectionString);
                await connection.OpenAsync(cancellationToken);

                int sourceKey = await GetSourceKeyAsync(connection, "CSV");

                foreach (var p in products)
                {
                    string productId = p.ProductID;
                    string name = p.ProductName;
                    string category = p.Category;
                    decimal price = decimal.TryParse((string)p.Price, out var parsed) ? parsed : 0;

                    var sql = @"
                        INSERT INTO Dimension.DimProduct
                        (ProductCode, ProductName, Category, ListPrice, ValidFrom, ValidTo, IsCurrent, SourceKey)
                        VALUES
                        (@ProductCode, @ProductName, @Category, @ListPrice,
                         SYSDATETIME(), '9999-12-31', 1, @SourceKey)
                    ";

                    using var cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@ProductCode", productId);
                    cmd.Parameters.AddWithValue("@ProductName", name);
                    cmd.Parameters.AddWithValue("@Category", (object?)category ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ListPrice", price);
                    cmd.Parameters.AddWithValue("@SourceKey", sourceKey);

                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                _logger.LogInformation("DimProduct cargado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar DimProduct.");
                throw;
            }
        }

        private async Task<int> GetSourceKeyAsync(SqlConnection connection, string systemName)
        {
            var sql = @"SELECT SourceKey FROM Dimension.DimSource WHERE SystemName = @Name";
            using var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Name", systemName);

            var result = await cmd.ExecuteScalarAsync();
            if (result == null)
                throw new Exception("No se encontró SourceKey para CSV.");

            return Convert.ToInt32(result);
        }
    }
}
