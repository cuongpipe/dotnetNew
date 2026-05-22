using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp.Models;
using MyApp.Services;

public class IndexModel : PageModel
{
    private readonly DataService _dataService;

    public IndexModel(DataService dataService)
    {
        _dataService = dataService;
    }

    public List<Product> Products { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SearchKeyword { get; set; }

    public void OnGet()
    {
        var allProducts = _dataService.GetAll();
        
        // Chức năng Tìm kiếm
        if (!string.IsNullOrEmpty(SearchKeyword))
        {
            Products = allProducts.Where(p => p.Name.Contains(SearchKeyword, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        else
        {
            Products = allProducts;
        }
    }

    // Chức năng Xóa
    public IActionResult OnPostDelete(int id)
    {
        _dataService.Delete(id);
        return RedirectToPage();
    }
}