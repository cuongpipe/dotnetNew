using System;
using System.ComponentModel.DataAnnotations;
namespace MyProject.Models {
  public class ProductModel {
    [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
    public string NameProduct {get;set;}

    [Required(ErrorMessage = "Giá sản phẩm phải là số dương")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Giá sản phẩm phải là số dương")]
    public decimal Price {get;set;}

    public string ? ImagePath {get;set;}
  }
}