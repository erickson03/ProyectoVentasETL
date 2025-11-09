using System.Text.Json;
using Microsoft.Extensions.Logging;
using VentasETL.Application.Load;
using VentasETL.Domain.Models;

namespace VentasETL.Infrastructure.Load
{
    public sealed class FileLoader : ILoader<Producto>
    {
        private readonly ILogger<FileLoader> _logger;

        public FileLoader(ILogger<FileLoader> logger)
        {
            _logger = logger;
        }

        public async Task LoadAsync(IReadOnlyList<Producto> data, CancellationToken ct = default)
        {
            if (data is null || data.Count == 0)
            {
                _logger.LogWarning("No hay datos para cargar.");
                return;
            }

            // Ruta raíz del proyecto (sube 3 niveles desde bin\Debug\net8.0)
            var projectRoot = Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

            // Crear la carpeta 'output' al mismo nivel que 'data' y 'staging'
            var outputDir = Path.Combine(projectRoot, "output");
            Directory.CreateDirectory(outputDir);

            // Generar el nombre del archivo con timestamp
            var fileName = $"productos_load_{DateTime.UtcNow:yyyyMMddHHmmss}.json";
            var fullPath = Path.Combine(outputDir, fileName);

            // Serializar los datos
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(fullPath, json, ct);

            _logger.LogInformation("Datos cargados exitosamente en {File}", fullPath);
        }

    }
}
