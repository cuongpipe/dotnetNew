using ContosoUniversity.Models;
using System;
using System.Linq;

namespace ContosoUniversity.Data
{
    public static class DbInitializer
    {
        public static void Initialize(SchoolContext context)
        {
            // Kiểm tra xem DB đã được tạo chưa
            context.Database.EnsureCreated();

            // Nếu bảng Student đã có dữ liệu rồi thì dừng, không nạp trùng nữa
            if (context.Student.Any())
            {
                return;   // DB đã có dữ liệu mẫu
            }

            // 1. Khởi tạo danh sách Sinh viên mẫu
            var students = new Student[]
            {
                new Student{FirstMidName="Cường",LastName="Long Quốc",EnrollmentDate=DateTime.Parse("2023-09-01")},
                new Student{FirstMidName="Đăng",LastName="Nguyễn Hải",EnrollmentDate=DateTime.Parse("2023-09-01")},
                new Student{FirstMidName="Phát",LastName="Trần Minh",EnrollmentDate=DateTime.Parse("2023-09-01")},
                new Student{FirstMidName="Gun",LastName="Dong",EnrollmentDate=DateTime.Parse("2024-09-01")},
                new Student{FirstMidName="Nhung",LastName="Hoàng Thị",EnrollmentDate=DateTime.Parse("2024-09-01")}
            };

            context.Student.AddRange(students);
            context.SaveChanges();

            // 2. Khởi tạo danh sách Môn học (Course)
            var courses = new Course[]
            {
                new Course{CourseID=1050,Title="Lập trình .NET",Credits=3},
                new Course{CourseID=4022,Title="Phân tích thiết kế hệ thống",Credits=3},
                new Course{CourseID=4041,Title="Công nghệ phần mềm",Credits=3},
                new Course{CourseID=1045,Title="Cấu trúc dữ liệu",Credits=4}
            };

            context.Course.AddRange(courses);
            context.SaveChanges();

            // 3. Khởi tạo Đăng ký môn học và Điểm (Enrollment)
            var enrollments = new Enrollment[]
            {
                new Enrollment{StudentID=1,CourseID=1050,Grade=Grade.A},
                new Enrollment{StudentID=1,CourseID=4022,Grade=Grade.B},
                new Enrollment{StudentID=2,CourseID=1050,Grade=Grade.B},
                new Enrollment{StudentID=2,CourseID=4041,Grade=Grade.C},
                new Enrollment{StudentID=3,CourseID=1045,Grade=Grade.A},
                new Enrollment{StudentID=4,CourseID=1050,Grade=Grade.F}
            };

            context.Enrollment.AddRange(enrollments);
            context.SaveChanges();
        }
    }
}