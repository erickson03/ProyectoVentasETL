using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VentasETL.Domain.Extract.Contracts;
using VentasETL.Domain.Models;

namespace VentasETL.Infrastructure.Extract.Api
{
    public sealed class ApiVentaSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
    }

    public sealed class ApiVentaExtractor : IExtractor<Venta>
    {
        private readonly HttpClient _httpClient;
        private readonly ApiVentaSettings _settings;
        private readonly ILogger<ApiVentaExtractor> _logger;

        public ApiVentaExtractor(HttpClient httpClient, IOptions<ApiVentaSettings> options, ILogger<ApiVentaExtractor> logger)
        {
            _httpClient = httpClient;
            _settings = options.Value;
            _logger = logger;
        }

        public string SourceName => "api";

        public async Task<IReadOnlyList<Venta>> ExtractAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("Extrayendo ventas desde API externa: {Url}", _settings.BaseUrl);

            try
            {
                var data = await _httpClient.GetFromJsonAsync<List<Venta>>($"{_settings.BaseUrl}/Ventas", ct);
                _logger.LogInformation("Ventas extraídas desde API: {Count}", data?.Count ?? 0);
                return data ?? new List<Venta>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error durante la extracción desde API REST");
                return Array.Empty<Venta>();
            }
        }
    }
}
