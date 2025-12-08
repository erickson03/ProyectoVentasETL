using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using VentasETL.Application.DataWarehouse.Orchestrators;
// Application
using VentasETL.Application.Extract;
using VentasETL.Application.Load;
using VentasETL.Application.Transform;
using VentasETL.Domain.DataWarehouse.Contracts;
// Domain
using VentasETL.Domain.Extract;
using VentasETL.Domain.Extract.Contracts;
using VentasETL.Domain.Models;
using VentasETL.Domain.Staging;
using VentasETL.Domain.Staging.Contracts;
using VentasETL.Infrastructure.DataWarehouse.Cleaners;
using VentasETL.Infrastructure.DataWarehouse.Loaders;
// Infrastructure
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
        // Settings
        services.Configure<CsvSettings>(context.Configuration.GetSection("CsvSettings"));
        services.Configure<StagingSettings>(context.Configuration.GetSection("StagingSettings"));
        services.Configure<ApiVentaSettings>(context.Configuration.GetSection("ApiVentaSettings"));

        // Extract
        services.AddScoped<IExtractor<Producto>, CsvProductoExtractor>();
        services.AddHttpClient<IExtractor<VentaRaw>, ApiVentaExtractor>();

        // Transform
        services.AddSingleton<ITransformer<Producto, Producto>, ProductoTransformer>();

        // Staging
        services.AddSingleton<IStagingWriter, FileStagingWriter>();

        // Load (Producto)
        services.AddSingleton<ILoader<Producto>, FileLoader>();

        // Orchestrators
        services.AddScoped<IExtractionOrchestrator, ExtractionOrchestrator>();
        services.AddScoped<IDimensionLoaderOrchestrator, DimensionLoaderOrchestrator>();
        services.AddScoped<FactSalesOrchestrator>();

        // ================================
        // DIMENSION LOADERS (OBLIGATORIOS)
        // ================================
        services.AddScoped<IDimensionLoader, DimSourceLoader>();    
        services.AddScoped<IDimensionLoader, DimGeographyLoader>();
        services.AddScoped<IDimensionLoader, DimCustomerLoader>();
        services.AddScoped<IDimensionLoader, DimProductLoader>();
        services.AddScoped<IDimensionLoader, DimChannelLoader>();
        services.AddScoped<IDimensionLoader, DimCurrencyLoader>();
        services.AddScoped<IDimensionLoader, DimSellerLoader>();
        services.AddScoped<IDimensionLoader, DimStoreLoader>();
        services.AddScoped<IDimensionLoader, DimDateLoader>();

        // DW Clean + Load
        services.AddSingleton<IDimensionCleaner, DimensionCleaner>();
        services.AddSingleton<IFactSalesCleaner, FactSalesCleaner>();
        services.AddScoped<IFactSalesLoader, FactSalesLoader>();

        // Worker
        services.AddHostedService<Worker>();
    });

await builder.RunConsoleAsync();
