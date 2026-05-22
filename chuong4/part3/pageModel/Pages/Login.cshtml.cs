using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
namespace pageModel.Pages{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string Message { get; set; }
        
        public void OnGet()
        {
            Message = "Please enter your username and password.";
            Console.WriteLine("OnGet method called!");
        }

        public void OnPost()
        {
            if (Username == "admin" && Password == "123")
            {
                Message = "Đăng nhập thành công!";
            }
            else
            {
                Message = "Sai tên đăng nhập hoặc mật khẩu.";
            }
        }
    }



}