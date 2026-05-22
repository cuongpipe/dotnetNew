using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyRazorApp.Data;
using MyRazorApp.Models;

namespace MyRazorAppp.Pages.Products
{
    public class detailproModel : PageModel
    {
        // THÊM DẤU ? VÀO ĐÂY ĐỂ CHẶN CẢNH BÁO VÀNG
        public Product? Product { get; set; } 
        
        public void OnGet(int? id)
        {
            if (id == null)
            {
                ViewData["Title"] = "Danh sách sản phẩm";
            }
            else
            {
                ViewData["Title"] = $"Thông tin sản phẩm (ID={id.Value})";
                Product = ProductData.Products.FirstOrDefault(p => p.Id == id.Value);

            }
            
        }
    }
}