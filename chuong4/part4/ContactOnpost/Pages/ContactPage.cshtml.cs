using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ContactOnpost.Models; // Khai báo này để nhận diện class Contact

namespace ContactOnpost.Pages
{
    public class ContactPageModel : PageModel
    {
        // [BindProperty] đặt ở đây là đúng
        [BindProperty]
        public Contact contact { get; set; }

        public string thongbao { get; set; }

        public ContactPageModel()
        {
            contact = new Contact();
        }

        public void OnGet() { }

        public void OnPost()
        {
            if (ModelState.IsValid)
            {
                thongbao = "Dữ liệu gửi đến hợp lệ";
            }
            else
            {
                thongbao = "Dữ liệu không hợp lệ";
            }
        }
    }
}