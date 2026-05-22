using MyApp.Models;

namespace MyApp.Services
{
    public class DataService
    {
        private List<Product> _products = new List<Product>();

        public List<Product> GetAll() => _products;

        public Product GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public void Add(Product product)
        {
            product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            _products.Add(product);
        }

        public void Delete(int id)
        {
            var product = GetById(id);
            if (product != null) _products.Remove(product);
        }


        public void Update(Product updatedProduct)
        {
            var existingProduct = GetById(updatedProduct.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = updatedProduct.Name;
                existingProduct.Price = updatedProduct.Price;
                existingProduct.Description = updatedProduct.Description;
                
                // Chỉ cập nhật ảnh nếu có ảnh mới truyền vào
                if (!string.IsNullOrEmpty(updatedProduct.ImagePath))
                {
                    existingProduct.ImagePath = updatedProduct.ImagePath;
                }
            }
        }
        
    }
}