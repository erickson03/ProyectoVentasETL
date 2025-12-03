using Microsoft.Extensions.Logging;
using VentasETL.Domain.DataWarehouse.Contracts;

namespace VentasETL.Application.DataWarehouse.Orchestrators
{
    public class DimensionLoaderOrchestrator : IDimensionLoaderOrchestrator
    {
        private readonly IDimensionCleaner _cleaner;
        private readonly IEnumerable<IDimensionLoader> _loaders;
        private readonly ILogger<DimensionLoaderOrchestrator> _logger;

        public DimensionLoaderOrchestrator(
            IDimensionCleaner cleaner,
            IEnumerable<IDimensionLoader> loaders,
            ILogger<DimensionLoaderOrchestrator> logger)
        {
            _cleaner = cleaner;
            _loaders = loaders;
            _logger = logger;
        }

        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("=== INICIANDO PROCESO DE CARGA DE DIMENSIONES DW ===");

            // 1. Limpiar todas las dimensiones (y fact)
            await _cleaner.CleanAsync(cancellationToken);

            // 2. Ejecutar los loaders en orden
            foreach (var loader in _loaders)
            {
                _logger.LogInformation($"Cargando dimensión: {loader.GetType().Name}");
                await loader.LoadAsync(cancellationToken);
            }

            _logger.LogInformation("=== DIMENSIONES CARGADAS EXITOSAMENTE ===");
        }
    }
}
