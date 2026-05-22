using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyRazorApp.Data;
using MyRazorApp.Models;
namespace MyRazorApp.Pages.Products
{
    public class ListModel : PageModel
    {
        public List<Product> Products { get; set; }
        public void OnGet()
        {
            Products = ProductData.Products; // Load danh sách sản phẩm từ ProductData
        }
    }
}