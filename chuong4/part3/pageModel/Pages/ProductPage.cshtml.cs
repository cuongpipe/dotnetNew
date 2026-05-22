using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ECommerce.Models;
namespace ECommerce.Pages
{
    public class ProductPageModel : PageModel
    {
        private readonly ProductService _productService;

        public ProductPageModel(ProductService productService)
        {
            _productService = productService;
        }

        // --- PROPERTIES ĐỂ RENDER LÊN VIEW ---
        public List<Product> Products { get; set; }
        public Product SelectedProduct { get; set; }

        // Binding cho tính năng Tìm kiếm (Bài 5)
        [BindProperty(SupportsGet = true)]
        public string? SearchKeyword { get; set; }

        // Binding cho tính năng Tạo mới (Bài 4)
        [BindProperty]
        public Product NewProduct { get; set; }

        // --- HANDLER METHODS ---

        // Bài 2 & Bài 5: Tải danh sách, xử lý tìm kiếm và xem chi tiết theo Id
        public void OnGet(int? id)
        {
            // Tìm kiếm sản phẩm
            if (!string.IsNullOrEmpty(SearchKeyword))
            {
                Products = _productService.GetAll()
                    .Where(p => p.Name.Contains(SearchKeyword, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            else
            {
                Products = _productService.GetAll();
            }

            // Hiển thị chi tiết nếu có tham số id
            if (id.HasValue)
            {
                SelectedProduct = _productService.GetById(id.Value);
            }
        }

        // Bài 3: Named Handler cho việc Nạp tất cả sản phẩm
        public IActionResult OnGetLoadAll()
        {
            _productService.LoadAll();
            return RedirectToPage();
        }

        // Bài 3: Named Handler cho việc Xóa tất cả sản phẩm
        public IActionResult OnGetRemoveAll()
        {
            _productService.RemoveAll();
            return RedirectToPage();
        }

        // Bài 4: Xử lý Form thêm mới sản phẩm
        public IActionResult OnPostCreate()
        {
            // Nếu dữ liệu bị lỗi (Không hợp lệ)
            if (!ModelState.IsValid)
            {
                // BƯỚC SỬA LỖI: Load lại danh sách sản phẩm trước khi trả về Page()
                // Nếu không có dòng này, biến Products sẽ bị null và biến mất khỏi giao diện
                Products = _productService.GetAll();
                
                // Giữ người dùng ở lại trang cũ và hiện lỗi
                return Page(); 
            }

            // Nếu dữ liệu ngon lành, chuẩn 100%
            _productService.Add(NewProduct);
            return RedirectToPage(); // Thêm thành công thì tải lại trang hoàn toàn mới
        }
    }
}