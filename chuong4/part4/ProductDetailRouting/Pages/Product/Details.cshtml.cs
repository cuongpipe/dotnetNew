using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyRazorApp.Data;
using MyRazorApp.Models;
namespace MyRazorApp.Pages.Products
{
    public class DetailsModel : PageModel
    {
        public Product Product { get; set; }
       
        public IActionResult OnGet(int id)
        {
            Product = ProductData.Products.FirstOrDefault(p => p.Id == id);
            if (Product == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}