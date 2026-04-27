using ProductStoreApi.Models;

namespace ProductStoreApi.Services
{
    public interface IProductService
    {
        List<Product> GetAll();

        Product? GetById(int id);

        Product Add(Product product);

        bool Update(int id, Product product);

        bool Delete(int id);
    }
}