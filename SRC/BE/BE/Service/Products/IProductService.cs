using BE.Models;
using System.Collections.Generic;

namespace BE.Service.Products
{
    public interface IProductService
    {
        List<Product> GetAllProduct();
        bool AddProduct(Product product);
        bool UpdateProduct(Product product);
        bool RemoveProduct(Product product);
    }
}
