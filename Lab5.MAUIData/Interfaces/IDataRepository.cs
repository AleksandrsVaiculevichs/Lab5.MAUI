using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab5.MAUIData.Models;

namespace Lab5.MAUIData.Interfaces
{
    public interface IDataRepository
    {
        Task<Basket[]> GetBasketAsync();

        Task<Product[]> GetBasketProductAsync(int basketID);

        Task DeleteProduct(int basketID, int productID);
        Task UpdateBasketAsync(Basket basket);
    }
}
