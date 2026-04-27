using ProductStoreApi.Data;
using ProductStoreApi.Models;

namespace ProductStoreApi.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public List<Product> GetAll()
        {
            return _context.Products.ToList();
        }

        public Product? GetById(int id)
        {
            return _context.Products.Find(id);
        }

        public Product Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
            return product;
        }

        public bool Update(int id, Product product)
        {
            var existing = _context.Products.Find(id);

            if (existing == null)
                return false;

            existing.Name = product.Name;
            existing.Brand = product.Brand;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.Category = product.Category;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return false;

            _context.Products.Remove(product);
            _context.SaveChanges();

            return true;
        }
    }
}