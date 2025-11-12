using System.Net.Http.Json;
using OrderService.Models;

namespace OrderService.Services
{
    // Typed client to call ProductService
    public class ProductApiClient
    {
        private readonly HttpClient _client;

        public ProductApiClient(HttpClient client)
        {
            _client = client;
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var response = await _client.GetAsync($"/api/products/{id}", cancellationToken);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<ProductDto?>(cancellationToken: cancellationToken);
        }
    }
}

