using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using VentasETL.Application.Extract;
using VentasETL.Application.Load;
using VentasETL.Application.Staging;
using VentasETL.Application.Transform;
using VentasETL.Application.DataWarehouse.Orchestrators;
using VentasETL.Domain.Extract.Contracts;
using VentasETL.Domain.Models;
using VentasETL.Domain.DataWarehouse.Contracts;
using VentasETL.Infrastructure.Extract.Api;
using VentasETL.Infrastructure.Extract.Csv;
using VentasETL.Infrastructure.Load;
using VentasETL.Infrastructure.Staging;
using VentasETL.Infrastructure.DataWarehouse.Cleaners;
using VentasETL.Infrastructure.DataWarehouse.Loaders;

var builder = Host.CreateDefaultBuilder(args)
    .UseSerilog((ctx, lc) =>
        lc.ReadFrom.Configuration(ctx.Configuration)
          .WriteTo.Console())
    .ConfigureServices((context, services) =>
    {
        // ---------------------
        // CONFIGURACIÓN GENERAL
        // ---------------------
        services.Configure<CsvSettings>(context.Configuration.GetSection("CsvSettings"));
        services.Configure<StagingSettings>(context.Configuration.GetSection("StagingSettings"));
        services.Configure<ApiVentaSettings>(context.Configuration.GetSection("ApiVentaSettings"));


        // ---------------------
        //       EXTRACT
        // ---------------------
        services.AddScoped<IExtractor<Producto>, CsvProductoExtractor>();
        services.AddHttpClient<IExtractor<Venta>, ApiVentaExtractor>();


        // ---------------------
        //     TRANSFORM
        // ---------------------
        services.AddSingleton<ITransformer<Producto, Producto>, ProductoTransformer>();


        // ---------------------
        //      STAGING
        // ---------------------
        services.AddSingleton<IStagingWriter, FileStagingWriter>();


        // ---------------------
        //       LOAD
        // ---------------------
        services.AddSingleton<ILoader<Producto>, FileLoader>();


        // ---------------------
        //   ORQUESTADOR EXTRACT
        // ---------------------
        services.AddScoped<IExtractionOrchestrator, ExtractionOrchestrator>();


        // ---------------------
        //      DATA WAREHOUSE
        // ---------------------

        // CLEANER (singleton)
        services.AddSingleton<IDimensionCleaner, DimensionCleaner>();

        // LOADERS DE DIMENSIONES 
        services.AddScoped<IDimensionLoader, DimSourceLoader>();
        services.AddScoped<IDimensionLoader, DimGeographyLoader>();
        services.AddScoped<IDimensionLoader, DimCustomerLoader>();
        services.AddScoped<IDimensionLoader, DimProductLoader>();
        services.AddScoped<IDimensionLoader, DimChannelLoader>();
        services.AddScoped<IDimensionLoader, DimCurrencyLoader>();
        services.AddScoped<IDimensionLoader, DimSellerLoader>();
        services.AddScoped<IDimensionLoader, DimStoreLoader>();
        services.AddScoped<IDimensionLoader, DimDateLoader>();

        // ORQUESTADOR DE DIMENSIONES
        services.AddScoped<IDimensionLoaderOrchestrator, DimensionLoaderOrchestrator>();


        // ---------------------
        //       WORKER
        // ---------------------
        services.AddHostedService<Worker>();
    });

await builder.RunConsoleAsync();
