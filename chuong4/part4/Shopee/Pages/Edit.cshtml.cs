using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Pages
{
    public class EditModel : PageModel
    {
        private readonly DataService _dataService;

        public EditModel(DataService dataService)
        {
            _dataService = dataService;
        }

        [BindProperty]
        public Product EditProduct { get; set; } = default!;

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        // Bắt ID trên URL để lôi data cũ ra đắp lên Form
        public IActionResult OnGet(int id)
        {
            var product = _dataService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            EditProduct = product;
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var existingProduct = _dataService.GetById(EditProduct.Id);
            if (existingProduct == null) return NotFound();

            // Xử lý Upload Ảnh Mới (Nếu có)
            if (ImageFile != null)
            {
                var uploadsFolder = Path.Combine("wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }
                EditProduct.ImagePath = "/uploads/" + uniqueFileName;
            }
            else
            {
                // Nếu không upload ảnh mới, chép lại đường dẫn ảnh cũ
                EditProduct.ImagePath = existingProduct.ImagePath;
            }

            _dataService.Update(EditProduct);
            
            // Sửa xong thì văng về trang danh sách
            return RedirectToPage("Index"); 
        }
    }
}