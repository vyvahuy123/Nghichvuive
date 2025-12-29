using Microsoft.EntityFrameworkCore;
using BE.Data;
using BE.Models;

namespace BE.Service.Products
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context)
        {
            _context = context;
        }
        public bool AddProduct(Product product)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAllProduct()
        {
            return _context.Products.ToList();
        }

        public bool RemoveProduct(Product product)
        {
            throw new NotImplementedException();
        }

        public bool UpdateProduct(Product product)
        {
            throw new NotImplementedException();
        }
    }
}
