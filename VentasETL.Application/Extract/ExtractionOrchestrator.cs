using Microsoft.Extensions.Logging;
using VentasETL.Domain.Staging.Contracts;
using VentasETL.Application.Transform;
using VentasETL.Application.Load;
using VentasETL.Domain.Extract.Contracts;
using VentasETL.Domain.Models;

namespace VentasETL.Application.Extract
{
    public sealed class ExtractionOrchestrator : IExtractionOrchestrator
    {
        private readonly IEnumerable<IExtractor<Producto>> _productoExtractors;
        private readonly IEnumerable<IExtractor<Venta>> _ventaExtractors;
        private readonly ITransformer<Producto, Producto> _productoTransformer;
        private readonly IStagingWriter _staging;
        private readonly ILoader<Producto> _productoLoader;
        private readonly ILogger<ExtractionOrchestrator> _logger;

        public ExtractionOrchestrator(
            IEnumerable<IExtractor<Producto>> productoExtractors,
            IEnumerable<IExtractor<Venta>> ventaExtractors,
            ITransformer<Producto, Producto> productoTransformer,
            IStagingWriter staging,
            ILoader<Producto> productoLoader,
            ILogger<ExtractionOrchestrator> logger)
        {
            _productoExtractors = productoExtractors;
            _ventaExtractors = ventaExtractors;
            _productoTransformer = productoTransformer;
            _staging = staging;
            _productoLoader = productoLoader;
            _logger = logger;
        }

        public async Task RunAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("== INICIANDO PROCESO ETL ==");

            // ETL para PRODUCTOS
            foreach (var extractor in _productoExtractors)
            {
                _logger.LogInformation("-- Fuente: {Source} (Productos) --", extractor.SourceName);
                var extracted = await extractor.ExtractAsync(ct);
                _logger.LogInformation("Productos extraídos: {Count}", extracted.Count);

                var transformed = _productoTransformer.Transform(extracted);
                await _staging.WriteAsync($"productos_{extractor.SourceName}", transformed, ct);
                await _productoLoader.LoadAsync(transformed, ct);
            }

            // ETL para VENTAS (API)
            foreach (var extractor in _ventaExtractors)
            {
                _logger.LogInformation("-- Fuente: {Source} (Ventas) --", extractor.SourceName);
                var ventas = await extractor.ExtractAsync(ct);
                _logger.LogInformation("Ventas extraídas: {Count}", ventas.Count);

                // En esta etapa se podría hacer transformaciones o staging para ventas también
                await _staging.WriteAsync($"ventas_{extractor.SourceName}", ventas, ct);
            }

            _logger.LogInformation("== ETL COMPLETADO EXITOSAMENTE ==");
        }
    }
}
