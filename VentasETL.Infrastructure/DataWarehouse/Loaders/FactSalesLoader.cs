using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VentasETL.Domain.DataWarehouse.Contracts;
using VentasETL.Domain.Models;

namespace VentasETL.Infrastructure.DataWarehouse.Loaders
{
    public class FactSalesLoader : IFactSalesLoader
    {
        private readonly string _connString;
        private readonly ILogger<FactSalesLoader> _logger;

        public FactSalesLoader(IConfiguration config, ILogger<FactSalesLoader> logger)
        {
            _connString = config.GetConnectionString("DataWarehouseConnection")
                ?? throw new Exception("DataWarehouseConnection no encontrada.");

            _logger = logger;
        }

        public async Task LoadAsync(IReadOnlyList<VentaRaw> ventas, CancellationToken token = default)
        {
            _logger.LogInformation("== OPTIMIZADO: Cargando {Count} ventas ==", ventas.Count);

            using var conn = new SqlConnection(_connString);
            await conn.OpenAsync(token);

            // ----------------------------------------------------
            // 1) Cargar claves de DIMENSIONES en memoria
            // ----------------------------------------------------
            var productMap = await LoadMap(conn, token, "SELECT ProductCode, ProductKey FROM Dimension.DimProduct WHERE IsCurrent = 1");
            var customerMap = await LoadMap(conn, token, "SELECT CustomerIdExt, CustomerKey FROM Dimension.DimCustomer WHERE IsCurrent = 1");
            var geoMap = await LoadMap(conn, token, "SELECT CustomerKey, GeoKey FROM Dimension.DimCustomer");
            var sourceMap = await LoadMap(conn, token, "SELECT SystemName, SourceKey FROM Dimension.DimSource");
            var channelMap = await LoadMap(conn, token, "SELECT ChannelCode, ChannelKey FROM Dimension.DimChannel");
            var currencyKey = await LoadSingleValue(conn, token, "SELECT TOP 1 CurrencyKey FROM Dimension.DimCurrency ORDER BY CurrencyKey");

            int sourceAPI = sourceMap.TryGetValue("API", out var sKey) ? sKey : 0;
            int channelOnline = channelMap.TryGetValue("ONLINE", out var cKey) ? cKey : 0;

            // ----------------------------------------------------
            // 2) Procesamiento en batch (mejor rendimiento)
            // ----------------------------------------------------
            int batchSize = 1000;
            int processed = 0;
            var sb = new System.Text.StringBuilder();

            foreach (var v in ventas)
            {
                if (!productMap.TryGetValue(v.ProductId.ToString(), out int productKey)) continue;
                if (!customerMap.TryGetValue(v.CustomerId.ToString(), out int customerKey)) continue;

                geoMap.TryGetValue(customerKey.ToString(), out int geoKey);

                int dateKey = int.Parse(v.FechaVenta.ToString("yyyyMMdd"));

                sb.AppendLine($@"
({dateKey}, {productKey}, {customerKey},
 {(geoKey == 0 ? "NULL" : geoKey)},
 NULL, NULL,
 {channelOnline}, {currencyKey},
 {sourceAPI},
 '{v.IdVenta}', {v.LineNumber},
 {v.Cantidad}, {v.PrecioUnitario},
 0, NULL, SYSUTCDATETIME()
),");

                processed++;

                if (processed % batchSize == 0)
                    await ExecuteBatchAsync(sb, conn, token);
            }

            await ExecuteBatchAsync(sb, conn, token);

            _logger.LogInformation("== FACT SALES CARGADO (OPTIMIZADO) ==");
        }

        private async Task ExecuteBatchAsync(System.Text.StringBuilder sb, SqlConnection conn, CancellationToken token)
        {
            if (sb.Length == 0) return;

            string insert = @"
INSERT INTO Fact.FactSales
(DateKey, ProductKey, CustomerKey, GeoKey, StoreKey, SellerKey, ChannelKey, CurrencyKey,
 SourceKey, InvoiceId, InvoiceLineNo, Quantity, UnitPrice, DiscountAmt, TaxAmt, CreatedAt)
VALUES
" + sb.ToString().TrimEnd(',', '\n', '\r') + ";";

            sb.Clear();

            using var cmd = new SqlCommand(insert, conn);
            await cmd.ExecuteNonQueryAsync(token);
        }

        private async Task<Dictionary<string, int>> LoadMap(SqlConnection conn, CancellationToken token, string sql)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync(token);

            while (await reader.ReadAsync(token))
            {
                string key = reader[0].ToString()!;
                int value = Convert.ToInt32(reader[1]);
                map[key] = value;
            }

            return map;
        }

        private async Task<int> LoadSingleValue(SqlConnection conn, CancellationToken token, string sql)
        {
            using var cmd = new SqlCommand(sql, conn);
            object? result = await cmd.ExecuteScalarAsync(token);
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}
