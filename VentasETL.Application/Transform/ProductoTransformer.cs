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
                .Where(p =>
                    p is not null &&
                    p.ProductID > 0 &&
                    !string.IsNullOrWhiteSpace(p.ProductName)
                )
                .ToList();

            var transformed = validInput
                .Select(p => new Producto
                {
                    ProductID = p.ProductID,
                    ProductName = Capitalize(p.ProductName),
                    Category = Capitalize(p.Category),
                    Price = Math.Round(p.Price, 2),
                    Stock = p.Stock,
                    Source = p.Source,

                   
                    ProductCode = $"P{p.ProductID:D5}"
                })
                .ToList();

            _logger.LogInformation("Transformación completada. Productos válidos: {Count}", transformed.Count);

            return transformed;
        }

        private static string Capitalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Trim().ToLower();
            return char.ToUpper(value[0]) + value[1..];
        }
    }
}
