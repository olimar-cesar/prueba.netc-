using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;

namespace Product.Infrastructure.Services
{
    public class DiscountService : IDiscountService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<DiscountService> _logger;

        public DiscountService(HttpClient httpClient, ILogger<DiscountService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<decimal> GetDiscountAsync(int productId)
        {
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                var response = await _httpClient.GetAsync($"api/discount/{productId}", cts.Token);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Discount service returned {StatusCode} for product {ProductId}", response.StatusCode, productId);
                    return 0;
                }

                var discount = await response.Content.ReadFromJsonAsync<decimal>(cancellationToken: cts.Token);
                return discount;
            }
            catch (TaskCanceledException)
            {
                _logger.LogError("Discount service timed out for product {ProductId}", productId);
                return 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting discount for product {ProductId}", productId);
                return 0;
            }
        }
    }
}
