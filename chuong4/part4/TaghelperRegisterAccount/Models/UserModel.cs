using System.ComponentModel.DataAnnotations;
namespace MyRazorApp.Models
{
    public class UserModel
    {
        [Required]
        public string UserName { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, MinLength(6)]
        public string Password { get; set; }
    }
}