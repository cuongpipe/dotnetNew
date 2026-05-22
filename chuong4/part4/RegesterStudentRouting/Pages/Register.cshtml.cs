using System;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using MyProject.Models; // Đảm bảo StudentModel nằm trong namespace này

// THÊM NAMESPACE VÀO ĐỂ FILE GIAO DIỆN TÌM THẤY CLASS NÀY
namespace RegesterStudentRouting.Pages
{
    public class RegisterModel: PageModel 
    {
        // Thêm dấu ? vào để triệt tiêu cảnh báo CS8618
        [BindProperty]
        public StudentModel? Student { get; set; }

        [BindProperty]
        public IFormFile? AvatarFile { get; set; }

        public bool IsRegistered { get; set; } = false;

        public void OnGet() {}

        public IActionResult OnPost() 
        {
            if (!ModelState.IsValid) 
            {
                return Page();
            }

            // Xử lý upload ảnh
            if (AvatarFile != null && Student != null) 
            {
                var uploadsFolder = Path.Combine("wwwroot", "uploads");
                
                // Đảm bảo thư mục tồn tại trước khi copy file
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + AvatarFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                
                using(var fileStream = new FileStream(filePath, FileMode.Create)) 
                {
                    AvatarFile.CopyTo(fileStream);
                }
                
                Student.AvatarPath = "/uploads/" + uniqueFileName;
            }
            
            IsRegistered = true;
            
            return RedirectToPage("Success");


        }
    }
}