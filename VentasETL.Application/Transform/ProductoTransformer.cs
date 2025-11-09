using Microsoft.Extensions.Logging;
using VentasETL.Domain.Models;

namespace VentasETL.Application.Transform
{
    public sealed class ProductoTransformer : ITransformer<Producto, Producto>
    {
        private readonly ILogger<ProductoTransformer> _logger;

        public ProductoTransformer(ILogger<ProductoTransformer> logger)
        {
            _logger = logger;
        }

        public IReadOnlyList<Producto> Transform(IReadOnlyList<Producto> input)
        {
            if (input is null || input.Count == 0)
            {
                _logger.LogWarning("No se recibieron productos para transformar.");
                return Array.Empty<Producto>();
            }

            _logger.LogInformation("Iniciando transformación de {Count} productos", input.Count);

            var validInput = input
                 .Where(p => p is not null && !string.IsNullOrWhiteSpace(p.ProductCode))
                 .ToList();

            var transformed = validInput
                .Select(p => new Producto
                {
                    ProductCode = p.ProductCode.Trim().ToUpper(),
                    ProductName = Capitalize(p.ProductName ?? string.Empty),
                    Category = Capitalize(p.Category ?? string.Empty),
                    Subcategory = Capitalize(p.Subcategory ?? string.Empty),
                    Brand = Capitalize(p.Brand ?? string.Empty),
                    ListPrice = Math.Round(p.ListPrice ?? 0, 2),
                    Source = p.Source
                })
                .ToList();

            _logger.LogInformation("Transformación completada. Productos válidos: {Count}", transformed.Count);
            return transformed;
        }


        private static string? Capitalize(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;
            text = text.Trim().ToLower();
            return char.ToUpper(text[0]) + text[1..];
        }
    }
}
