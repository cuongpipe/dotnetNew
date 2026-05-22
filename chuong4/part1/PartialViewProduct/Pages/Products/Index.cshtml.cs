using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ECommerce.Models;

namespace ECommerce.Pages.Products
{
    public class IndexModel : PageModel
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public Product? SelectedProduct { get; set; }

        public void OnGet(int? id)
        {
            // Tạo dữ liệu mẫu
            Products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop Dell", Price = 15000000m, Description = "Laptop cấu hình cao" },
                new Product { Id = 2, Name = "iPhone 15", Price = 25000000m, Description = "Điện thoại Apple mới nhất" }
            };

            // Tìm sản phẩm nếu có ID truyền vào URL
            if (id.HasValue)
            {
                SelectedProduct = Products.FirstOrDefault(p => p.Id == id.Value);
            }
        }
    }
}
