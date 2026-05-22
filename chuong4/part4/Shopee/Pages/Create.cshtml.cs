using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp.Models;
using MyApp.Services;

public class CreateModel : PageModel
{
    private readonly DataService _dataService;

    public CreateModel(DataService dataService)
    {
        _dataService = dataService;
    }

    [BindProperty]
    public Product NewProduct { get; set; }

    [BindProperty]
    public IFormFile ImageFile { get; set; }

    public string Message { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        // Gỡ lỗi Validate của Id vì ta tự tăng Id trong Service
        ModelState.Remove("NewProduct.Id");

        if (!ModelState.IsValid)
        {
            return Page();
        }
        // Xử lý Upload Ảnh
        if (ImageFile != null)
        {
            var uploadsFolder = Path.Combine("wwwroot", "uploads");
            
            // Thêm 3 dòng này để check và tự động tạo folder nếu chưa có
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                ImageFile.CopyTo(fileStream);
            }
            NewProduct.ImagePath = "/uploads/" + uniqueFileName;
        }

        _dataService.Add(NewProduct);
        Message = "Thêm sản phẩm thành công!";
        
        // Reset form
        NewProduct = new Product(); 
        
        return Page();
    }
}