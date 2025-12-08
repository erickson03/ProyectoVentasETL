using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VentasETL.Domain.Extract;
using VentasETL.Domain.Extract.Contracts;
using VentasETL.Domain.Models;

namespace VentasETL.Infrastructure.Extract.Api
{
    public class ApiVentaExtractor : IExtractor<VentaRaw>
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiVentaExtractor> _logger;
        private readonly ApiVentaSettings _settings;

        public string SourceName => "API_VENTAS";

        public ApiVentaExtractor(
            HttpClient httpClient,
            IOptions<ApiVentaSettings> settings,
            ILogger<ApiVentaExtractor> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _settings = settings.Value;

            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
        }

        public async Task<IReadOnlyList<VentaRaw>> ExtractAsync(CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Extrayendo ventas desde API {Url}", _settings.BaseUrl + _settings.Endpoint);

                var ventas = await _httpClient.GetFromJsonAsync<List<VentaRaw>>(
                    _settings.Endpoint,
                    cancellationToken);

                if (ventas == null)
                {
                    _logger.LogWarning("La API no devolvió datos");
                    return Array.Empty<VentaRaw>();
                }

                return ventas;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extrayendo datos de la API");
                return Array.Empty<VentaRaw>();
            }
        }
    }
}
