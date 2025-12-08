using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Loaders
{
    public class DimCurrencyLoader : IDimensionLoader
    {
        private readonly string _dwConnectionString;
        private readonly ILogger<DimCurrencyLoader> _logger;

        public DimCurrencyLoader(
            IConfiguration config,
            ILogger<DimCurrencyLoader> logger)
        {
            _dwConnectionString = config.GetConnectionString("DataWarehouseConnection")
                ?? throw new Exception("No se encontró DataWarehouseConnection.");

            _logger = logger;
        }

        public async Task LoadAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Iniciando carga de Dimension.DimCurrency...");

                using var connection = new SqlConnection(_dwConnectionString);
                await connection.OpenAsync(cancellationToken);

                // Monedas permitidas
                var currencies = new List<(string Code, string Name, string Symbol)>
                {
                    ("USD", "US Dollar", "$"),
                    ("EUR", "Euro", "€"),
                    ("DOP", "Dominican Peso", "RD$"),
                    ("MXN", "Mexican Peso", "$"),
                    ("GBP", "British Pound", "£")
                };

                foreach (var cur in currencies)
                {
                    // Evitar duplicados
                    var existsSql = @"
                        SELECT COUNT(*) 
                        FROM Dimension.DimCurrency
                        WHERE CurrencyCode = @Code;
                    ";

                    using var existsCmd = new SqlCommand(existsSql, connection);
                    existsCmd.Parameters.AddWithValue("@Code", cur.Code);

                    int exists = Convert.ToInt32(await existsCmd.ExecuteScalarAsync(cancellationToken));
                    if (exists > 0)
                        continue;

                    // Insert simple sin SCD2
                    var insertSql = @"
                        INSERT INTO Dimension.DimCurrency
                        (CurrencyCode, CurrencyName, Symbol)
                        VALUES (@Code, @Name, @Symbol);
                    ";

                    using var insertCmd = new SqlCommand(insertSql, connection);
                    insertCmd.Parameters.AddWithValue("@Code", cur.Code);
                    insertCmd.Parameters.AddWithValue("@Name", cur.Name);
                    insertCmd.Parameters.AddWithValue("@Symbol", (object?)cur.Symbol ?? DBNull.Value);

                    await insertCmd.ExecuteNonQueryAsync(cancellationToken);
                }

                _logger.LogInformation("DimCurrency cargado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar DimCurrency.");
                throw;
            }
        }
    }
}
