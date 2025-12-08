using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VentasETL.Application.DataWarehouse.Orchestrators;
using VentasETL.Application.Extract;
using VentasETL.Domain.DataWarehouse.Contracts;

public sealed class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceProvider _serviceProvider;

    public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Worker iniciado");

        var inicio = DateTime.UtcNow;

        using var scope = _serviceProvider.CreateScope();

        // -----------------------------------------
        //  1. EXTRACCIÓN BASE (productos)
        // -----------------------------------------
        var extraction = scope.ServiceProvider.GetRequiredService<IExtractionOrchestrator>();
        await extraction.RunAsync(stoppingToken);

        // -----------------------------------------
        //  2. DIMENSIONES
        // -----------------------------------------
        _logger.LogInformation("Iniciando carga de dimensiones...");

        var dimOrchestrator =
            scope.ServiceProvider.GetRequiredService<IDimensionLoaderOrchestrator>();

        await dimOrchestrator.RunAsync(stoppingToken);

        _logger.LogInformation("Carga de dimensiones finalizada.");

        // -----------------------------------------
        //  3. FACT SALES (NUEVO)
        // -----------------------------------------
        _logger.LogInformation("Iniciando carga de FACT VENTAS...");

        var factOrchestrator =
            scope.ServiceProvider.GetRequiredService<FactSalesOrchestrator>();

        await factOrchestrator.RunAsync(stoppingToken);

        _logger.LogInformation("Carga de FACT VENTAS finalizada.");

        // -----------------------------------------
        //  FINAL
        // -----------------------------------------
        var fin = DateTime.UtcNow;
        var duracion = fin - inicio;

        _logger.LogInformation(
            "Worker finalizado. Tiempo total de ejecución: {Duracion} segundos",
            duracion.TotalSeconds.ToString("F2")
        );
    }
}
