using System;
using System.ComponentModel.DataAnnotations;
namespace MyProject.Models {
  public class StudentModel {
    [Required(ErrorMessage = "Họ tên không được để trống")]
    public string FullName {get;set;}

    [Required(ErrorMessage = "Email không hợp lệ")]
    [EmailAddress(ErrorMessage = "Định dạng email không đúng")]
    public string Email {get;set;}

    [Required(ErrorMessage = "Vui lòng chọn ngày sinh")]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth {get;set;}

    [Required(ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
    [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
    [DataType(DataType.Password)]
    public string Password {get;set;}

    public string ? AvatarPath {get;set;}
  }
}