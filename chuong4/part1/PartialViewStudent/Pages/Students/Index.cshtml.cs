using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ECommerce.Models;

namespace ECommerce.Pages.Students
{
    public class IndexModel : PageModel
    {
        public List<Student> Students { get; set; } = new List<Student>();
        public Student? SelectedStudent { get; set; }

        public void OnGet(string? id)
        {
            Students = new List<Student>
            {
                new Student { StudentId = "SV001", FullName = "Nguyễn Văn A", Major = "Công nghệ thông tin" },
                new Student { StudentId = "SV002", FullName = "Trần Thị B", Major = "Kinh tế" }
            };

            if (!string.IsNullOrEmpty(id))
            {
                SelectedStudent = Students.FirstOrDefault(s => s.StudentId == id);
            }
        }
    }
}