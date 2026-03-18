using ProductMangement1.Model;

namespace ProductMangement1.Services
{
    public class Service : IService
      {
        private readonly ApplicationDbContext applicationDbContext;

        public Service(ApplicationDbContext applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;
        }


        public void AddProduct(Product product)
        {
           applicationDbContext.Products.Add(product);
              applicationDbContext.SaveChanges();
        }

        public void DeleteProduct(int id)
        {
            var product = applicationDbContext.Products.Find(id);
            if (product != null)
            {
                applicationDbContext.Products.Remove(product);
                applicationDbContext.SaveChanges();
            }
        }

        public IEnumerable<Product> GetAllProducts()
        {
            var products = applicationDbContext.Products.ToList();
            return products;
        }

        public Product GetProductById(int id)
        {
            var product = applicationDbContext.Products.Find(id);
            return product;
        }

        public void UpdateProduct(Product product)
        {
            var existingProduct = applicationDbContext.Products.Find(product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                applicationDbContext.SaveChanges();
            }
        }
    }
}
