using ApiProductManagement.Data;
using ApiProductManagement.Models;
using ApiProductManagement.Repository.IRepository;

namespace ApiProductManagement.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public ICollection<Product> GetProducts()
        {
            return _context.Products.OrderBy(p => p.Id).ToList();
        }

        public ICollection<Product> GetProducts(int pageNumber, int pageSize, out int totalRecords)
        {
            totalRecords = _context.Products.Count();

            return _context.Products
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public Product? GetProduct(int productId)
        {
            return _context.Products.FirstOrDefault(p => p.Id == productId);
        }

        public bool ExistProduct(int productId)
        {
            return _context.Products.Any(p => p.Id == productId);
        }

        public bool ExistProduct(string name)
        {
            return _context.Products.Any(p => p.Name.ToLower() == name.ToLower());
        }

        public bool CreateProduct(Product product)
        {
            _context.Products.Add(product);
            return Save();
        }

        public bool UpdateProduct(Product product)
        {
            _context.Products.Update(product);
            return Save();
        }

        public bool DeleteProduct(Product product)
        {
            _context.Products.Remove(product);
            return Save();
        }

        public bool Save()
        {
            return _context.SaveChanges() >= 0;
        }
    }
}
