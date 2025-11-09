using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using VentasETL.Application.Extract;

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

        using (var scope = _serviceProvider.CreateScope())
        {
            var orchestrator = scope.ServiceProvider.GetRequiredService<IExtractionOrchestrator>();
            await orchestrator.RunAsync(stoppingToken);
        }

        var fin = DateTime.UtcNow;
        var duracion = fin - inicio;

        _logger.LogInformation("Worker finalizado. Tiempo total de ejecución: {Duracion} segundos", duracion.TotalSeconds.ToString("F2"));
    }

}
