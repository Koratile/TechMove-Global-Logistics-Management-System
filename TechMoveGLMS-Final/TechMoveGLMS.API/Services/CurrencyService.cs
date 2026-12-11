using System.Text.Json;

namespace TechMoveGLMS.API.Services
{
    public interface ICurrencyService
    {
        // Gets the current USD to ZAR exchange rate
        // Returns fallback rate if API is unavailable
        Task<decimal> GetUsdToZarRate();
    }

    public class CurrencyService : ICurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CurrencyService> _logger;

        // Fallback rate used when API is down
        // Based on approximate market rate as of April 2025
        private const decimal FALLBACK_RATE = 18.50m;

        public CurrencyService(HttpClient httpClient, ILogger<CurrencyService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // Fetches live exchange rate from external API
        // Includes try-catch to handle API failures gracefully
        public async Task<decimal> GetUsdToZarRate()
        {
            try
            {
                // Free API endpoint - no authentication required
                var response = await _httpClient.GetAsync("https://api.exchangerate-api.com/v4/latest/USD");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);

                    // Navigate JSON: rates → ZAR
                    if (doc.RootElement.TryGetProperty("rates", out var rates) &&
                        rates.TryGetProperty("ZAR", out var zarRate))
                    {
                        var rate = zarRate.GetDecimal();
                        _logger.LogInformation("Successfully fetched USD/ZAR rate: {Rate}", rate);
                        return rate;
                    }
                }

                _logger.LogWarning("Currency API returned {StatusCode}, using fallback rate",
                    response.StatusCode);
                return FALLBACK_RATE;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Currency API error, using fallback rate {Fallback}", FALLBACK_RATE);
                return FALLBACK_RATE;
            }
        }
    }
}
