using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using VentasETL.Application.Extract;
using VentasETL.Application.Load;
using VentasETL.Application.Staging;
using VentasETL.Application.Transform;
using VentasETL.Domain.Extract.Contracts;
using VentasETL.Domain.Models;
using VentasETL.Infrastructure.Extract.Api;
using VentasETL.Infrastructure.Extract.Csv;
using VentasETL.Infrastructure.Load;
using VentasETL.Infrastructure.Staging;

var builder = Host.CreateDefaultBuilder(args)
    .UseSerilog((ctx, lc) =>
        lc.ReadFrom.Configuration(ctx.Configuration)
          .WriteTo.Console())
    .ConfigureServices((context, services) =>
    {
        // Configuración de opciones
        services.Configure<CsvSettings>(context.Configuration.GetSection("CsvSettings"));
        services.Configure<StagingSettings>(context.Configuration.GetSection("StagingSettings"));
        services.Configure<ApiVentaSettings>(context.Configuration.GetSection("ApiVentaSettings"));

        // Extractores
        services.AddScoped<IExtractor<Producto>, CsvProductoExtractor>();
        services.AddHttpClient<IExtractor<Venta>, ApiVentaExtractor>();

        // Transformador
        services.AddSingleton<ITransformer<Producto, Producto>, ProductoTransformer>();

        // Staging
        services.AddSingleton<IStagingWriter, FileStagingWriter>();

        // Carga
        services.AddSingleton<ILoader<Producto>, FileLoader>();

        // Orquestador ETL
        services.AddScoped<IExtractionOrchestrator, ExtractionOrchestrator>();

        // Servicio Worker
        services.AddHostedService<Worker>();
    });

await builder.RunConsoleAsync();
