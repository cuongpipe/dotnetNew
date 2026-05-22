using System.ComponentModel.DataAnnotations;

namespace ContactOnpost.Models
{
    public class Contact
    {
        [Required(ErrorMessage = "Vui lòng nhập ID")]
        public int ContactId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Tên")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Họ")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; }
    }
}