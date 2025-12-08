using Microsoft.Extensions.Logging;
using VentasETL.Domain.DataWarehouse.Contracts;
using VentasETL.Domain.Extract.Contracts;
using VentasETL.Domain.Models;
using VentasETL.Domain.Staging.Contracts;

namespace VentasETL.Application.DataWarehouse.Orchestrators
{
    public class FactSalesOrchestrator
    {
        private readonly IExtractor<VentaRaw> _ventaExtractor;
        private readonly IStagingWriter _stagingWriter;
        private readonly IFactSalesCleaner _cleaner;
        private readonly IFactSalesLoader _loader;
        private readonly ILogger<FactSalesOrchestrator> _logger;

        public FactSalesOrchestrator(
            IExtractor<VentaRaw> ventaExtractor,
            IStagingWriter stagingWriter,
            IFactSalesCleaner cleaner,
            IFactSalesLoader loader,
            ILogger<FactSalesOrchestrator> logger)
        {
            _ventaExtractor = ventaExtractor;
            _stagingWriter = stagingWriter;
            _cleaner = cleaner;
            _loader = loader;
            _logger = logger;
        }

        public async Task RunAsync(CancellationToken token = default)
        {
            _logger.LogInformation("=== INICIANDO ETL FACT SALES ===");

            try
            {
                // ----------------------------------------------------
                // 1. EXTRAER DATOS DESDE API
                // ----------------------------------------------------
                var ventas = await _ventaExtractor.ExtractAsync(token);

                if (ventas == null || ventas.Count == 0)
                {
                    _logger.LogWarning("⚠ No se extrajeron ventas desde la API. Proceso detenido.");
                    return;
                }

                _logger.LogInformation("Ventas extraídas correctamente: {Count}", ventas.Count);

                // ----------------------------------------------------
                // 2. GUARDAR EN STAGING
                // ----------------------------------------------------
                await _stagingWriter.WriteAsync("ventas_api", ventas, token);
                _logger.LogInformation("Archivo de staging generado para FactSales.");

                // ----------------------------------------------------
                // 3. LIMPIAR FACT TABLE
                // ----------------------------------------------------
                await _cleaner.ClearAsync(token);
                _logger.LogInformation("FactSales limpiada correctamente.");

                // ----------------------------------------------------
                // 4. CARGAR FACT TABLE
                // ----------------------------------------------------
                _logger.LogInformation("Iniciando carga de FactSales...");
                await _loader.LoadAsync(ventas, token);

                _logger.LogInformation("=== ETL FACT SALES COMPLETADO ===");
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("⚠ Carga de FactSales cancelada por el usuario.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ ERROR crítico en el proceso FactSales.");
                throw; // mantiene trazabilidad
            }
        }
    }
}
