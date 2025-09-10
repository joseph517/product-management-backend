using ApiProductManagement.Models;

namespace ApiProductManagement.Repository.IRepository
{
    public interface IProductRepository
    {
        ICollection<Product> GetProducts();
        ICollection<Product> GetProducts(int pageNumber, int pageSize, out int totalRecords);
        Product? GetProduct(int productId);
        bool ExistProduct(int productId);
        bool ExistProduct(string name);
        bool CreateProduct(Product product);
        bool UpdateProduct(Product product);
        bool DeleteProduct(Product product);
        bool Save();
    }
}
