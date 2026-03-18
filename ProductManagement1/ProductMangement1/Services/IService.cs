using ProductMangement1.Model;

namespace ProductMangement1.Services
{
    public interface IService
    {
        IEnumerable<Product> GetAllProducts();
            Product GetProductById(int id);
            void AddProduct(Product product);
            void UpdateProduct(Product product);
            void DeleteProduct(int id);
    }
}
