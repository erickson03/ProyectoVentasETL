using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Infrastructure.DataWarehouse.Loaders
{
    public sealed class DimDateLoader : IDimensionLoader
    {
        private readonly string _connectionString;
        private readonly ILogger<DimDateLoader> _logger;

        public string DimensionName => "Dimension.DimDate";

        public DimDateLoader(IConfiguration configuration, ILogger<DimDateLoader> logger)
        {
            _connectionString = configuration.GetConnectionString("DataWarehouseConnection")
                ?? throw new Exception("No se encontró DataWarehouseConnection.");

            _logger = logger;
        }

        public async Task LoadAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Cargando DimDate (Optimizado y Completo)...");

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            // --------------------------------------------
            // 1. Cargar DateKeys existentes en memoria
            // --------------------------------------------
            var existingKeys = new HashSet<int>();

            using (var cmd = new SqlCommand("SELECT DateKey FROM Dimension.DimDate", connection))
            using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                    existingKeys.Add(reader.GetInt32(0));
            }

            _logger.LogInformation("Fechas existentes: {Count}", existingKeys.Count);

            // --------------------------------------------
            // 2. Crear rango completo
            // --------------------------------------------
            DateTime start = new(2020, 1, 1);
            DateTime end = new(2030, 12, 31);

            var table = CreateTableSchema();
            int batchSize = 500;

            for (var date = start; date <= end; date = date.AddDays(1))
            {
                int key = int.Parse(date.ToString("yyyyMMdd"));

                if (existingKeys.Contains(key))
                    continue;

                AddRow(table, date, key);

                if (table.Rows.Count >= batchSize)
                {
                    await BulkInsertAsync(table, connection, cancellationToken);
                    table.Clear();
                }
            }

            if (table.Rows.Count > 0)
                await BulkInsertAsync(table, connection, cancellationToken);

            _logger.LogInformation("DimDate cargado correctamente.");
        }

        // --------------------------------------------
        //  SCHEMA DEL DATATABLE
        // --------------------------------------------
        private static DataTable CreateTableSchema()
        {
            var table = new DataTable();
            table.Columns.Add("DateKey", typeof(int));
            table.Columns.Add("Date", typeof(DateTime));
            table.Columns.Add("Year", typeof(int));
            table.Columns.Add("Quarter", typeof(byte));
            table.Columns.Add("Month", typeof(byte));
            table.Columns.Add("MonthName", typeof(string));
            table.Columns.Add("Day", typeof(byte));
            table.Columns.Add("DayOfWeek", typeof(byte));
            table.Columns.Add("WeekOfYear", typeof(byte));
            table.Columns.Add("IsWeekend", typeof(bool));
            return table;
        }

        // --------------------------------------------
        //  Fila por cada fecha
        // --------------------------------------------
        private static void AddRow(DataTable table, DateTime date, int key)
        {
            var culture = CultureInfo.GetCultureInfo("es-ES");

            int quarter = (date.Month - 1) / 3 + 1;

            table.Rows.Add(
                key,
                date,
                date.Year,
                (byte)quarter,
                (byte)date.Month,
                culture.DateTimeFormat.GetMonthName(date.Month),
                (byte)date.Day,
                (byte)date.DayOfWeek,
                (byte)ISOWeek.GetWeekOfYear(date),
                date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
            );
        }

        // --------------------------------------------
        //  BulkCopy 
        // --------------------------------------------
        private static async Task BulkInsertAsync(DataTable table, SqlConnection connection, CancellationToken cancellationToken)
        {
            using var bulk = new SqlBulkCopy(connection)
            {
                DestinationTableName = "Dimension.DimDate",
                BatchSize = table.Rows.Count
            };

            bulk.ColumnMappings.Add("DateKey", "DateKey");
            bulk.ColumnMappings.Add("Date", "Date");
            bulk.ColumnMappings.Add("Year", "Year");
            bulk.ColumnMappings.Add("Quarter", "Quarter");
            bulk.ColumnMappings.Add("Month", "Month");
            bulk.ColumnMappings.Add("MonthName", "MonthName");
            bulk.ColumnMappings.Add("Day", "Day");
            bulk.ColumnMappings.Add("DayOfWeek", "DayOfWeek");
            bulk.ColumnMappings.Add("WeekOfYear", "WeekOfYear");
            bulk.ColumnMappings.Add("IsWeekend", "IsWeekend");

            await bulk.WriteToServerAsync(table, cancellationToken);
        }
    }
}
