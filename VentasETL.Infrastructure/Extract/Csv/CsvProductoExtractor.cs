using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Globalization;
using VentasETL.Domain.Extract.Contracts;
using VentasETL.Domain.Models;

namespace VentasETL.Infrastructure.Extract.Csv;

// ===============================
//     CSV SETTINGS CORREGIDO
// ===============================
public sealed class CsvSettings
{
    public string BasePath { get; set; } = "data/csv";

   // ARCHIVOS CORRECTOS (COINCIDEN CON appsettings.json)
   public string ProductsFile { get; set; } = "products.csv";
   public string CustomersFile { get; set; } = "customers.csv";
   public string OrdersFile { get; set; } = "orders.csv";
   public string OrderDetailsFile { get; set; } = "order_details.csv";
}


// ===============================
//     EXTRACTOR DE PRODUCTOS
// ===============================
public sealed class CsvProductoExtractor : IExtractor<Producto>
{
    private readonly CsvSettings _settings;
    private readonly ILogger<CsvProductoExtractor> _logger;

    public CsvProductoExtractor(IOptions<CsvSettings> options, ILogger<CsvProductoExtractor> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public string SourceName => "csv";

    public async Task<IReadOnlyList<Producto>> ExtractAsync(CancellationToken ct = default)
    {
               // AHORA SÍ: usa el nombre correcto del archivo
        var file = Path.Combine(_settings.BasePath, _settings.ProductsFile);

        _logger.LogInformation("Leyendo CSV de productos: {File}", file);

        if (!File.Exists(file))
        {
            _logger.LogWarning("No se encontró el archivo: {File}", file);
            return Array.Empty<Producto>();
        }

        using var reader = new StreamReader(file);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            DetectColumnCountChanges = true,
            MissingFieldFound = null,
            HeaderValidated = null
        });

        var list = new List<Producto>();

        await foreach (var r in csv.GetRecordsAsync<Producto>(ct))
            list.Add(r with { Source = "CSV" });

        _logger.LogInformation("Productos leídos: {Count}", list.Count);

        return list;
    }
}
