using ECommerce.Models;
namespace ECommerce.Services
{
    using ECommerce.Models;
    
    public class ProductService
    {
        private List<Product> _products = new List<Product>();

        public ProductService() => LoadAll(); // Khởi tạo dữ liệu mẫu

        public List<Product> GetAll() => _products;
        
        public Product GetById(int id) => _products.FirstOrDefault(p => p.Id == id);
        
        public void RemoveAll() => _products.Clear();
        
        public void LoadAll()
        {
            _products = new List<Product>
            {
                new Product { Id = 1, Name = "Iphone 14", Price = 1000 },
                new Product { Id = 2, Name = "Samsung Galaxy", Price = 800 }
            };
        }

        public void Add(Product p)
        {
            p.Id = _products.Any() ? _products.Max(x => x.Id) + 1 : 1;
            _products.Add(p);
        }
    }
}