using System.Net.Http.Json;

namespace TechMoveWebApp.Services
{
    public class ExchangeRateService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public ExchangeRateService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            // key from user secrets
            _apiKey = configuration["ExchangeRateApiKey"] ?? "";
        }

        public async Task<decimal> GetExchangeRateAsync(string baseCurrency, string targetCurrency)
        {
            if (string.IsNullOrEmpty(_apiKey)) return 1.0m;

            try
            {
                var url = $"https://v6.exchangerate-api.com/v6/{_apiKey}/pair/{baseCurrency}/{targetCurrency}";
                // i declare that i used chatgpts openai fo assistance
                var response = await _httpClient.GetFromJsonAsync<ExchangeRateResponse>(url);

                return response?.ConversionRate ?? 1.0m;
            }
            catch
            {
                // prevent app crash if api is down
                return 1.0m;
            }
        }
    }

    // This class matches the JSON structure sent by the API
    public class ExchangeRateResponse
    {
        public string result { get; set; } = string.Empty;
        [System.Text.Json.Serialization.JsonPropertyName("conversion_rate")]
        public decimal ConversionRate { get; set; }
    }
}