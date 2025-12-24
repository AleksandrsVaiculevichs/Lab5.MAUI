using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab5.MAUIData.Interfaces;
using Lab5.MAUIData.Models;

namespace Lab5.MAUIData.Services
{
    public class ApiDataRepository : IDataRepository
    {
        private readonly IBasketApiClient _basketApiClient;

        public ApiDataRepository(IBasketApiClient apiClient)
        {
            _basketApiClient = apiClient;
        }

        public async Task DeleteProduct(int basketID, int productID)
        {
            await _basketApiClient
                .DeleteItemAsync($"{BasketApiConstants.BasketsUrl}/{basketID}/{BasketApiConstants.ProductsUrl}/{productID}");
        }

        public async Task<Product[]> GetBasketProductAsync(int basketID)
        {
            var result = await _basketApiClient
.GetItemsAsync<Product>($"{BasketApiConstants.BasketsUrl}/{basketID}/{BasketApiConstants.ProductsUrl}");
            return result;
        }

        public async Task<Basket[]> GetBasketAsync()
        {
            var result = await _basketApiClient.GetItemsAsync<Basket>(BasketApiConstants.BasketsUrl);
            return result;
        }

        public async Task UpdateBasketAsync(Basket basket)
        {
            await _basketApiClient.UpdateItem<Basket>($"{BasketApiConstants.BasketsUrl}/{basket.Id}", basket);
        }
    }
}
