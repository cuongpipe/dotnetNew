using System;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using MyProject.Models; 

// THÊM NAMESPACE VÀO ĐỂ FILE GIAO DIỆN TÌM THẤY CLASS NÀY
namespace AddProductRouting.Pages
{
    public class AddProductModel: PageModel 
    {
        // Thêm dấu ? vào để triệt tiêu cảnh báo CS8618
        [BindProperty]
        public ProductModel? Product { get; set; }

        [BindProperty]
        public IFormFile? ImagePath { get; set; }

        public bool IsRegistered { get; set; } = false;

        public void OnGet() {}

        public IActionResult OnPost() 
        {
            if (!ModelState.IsValid) 
            {
                return Page();
            }

            // Xử lý upload ảnh
            if (ImagePath != null && Product != null) 
            {
                var uploadsFolder = Path.Combine("wwwroot", "uploads");
                
                // Đảm bảo thư mục tồn tại trước khi copy file
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + ImagePath.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                
                using(var fileStream = new FileStream(filePath, FileMode.Create)) 
                {
                    ImagePath.CopyTo(fileStream);
                }
                
                Product.ImagePath = "/uploads/" + uniqueFileName;
            }
            
            IsRegistered = true;
            
            TempData["SuccessMessage"] = "Thêm sản phẩm thành công!";           
             return Page();


        }
    }
}