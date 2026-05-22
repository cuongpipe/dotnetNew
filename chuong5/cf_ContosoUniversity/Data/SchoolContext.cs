using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ContosoUniversity.Models;

namespace cf_ContosoUniversity.Data
{
    public class SchoolContext : DbContext
    {
        public SchoolContext (DbContextOptions<SchoolContext> options)
            : base(options)
        {
        }

        // Khai báo đầy đủ 3 bảng dữ liệu dạng số ít để đồng bộ với mã nguồn hiện tại của ông
        public DbSet<ContosoUniversity.Models.Student> Student { get; set; } = default!;
        public DbSet<ContosoUniversity.Models.Course> Course { get; set; } = default!;
        public DbSet<ContosoUniversity.Models.Enrollment> Enrollment { get; set; } = default!;

        // Hàm bắt buộc phải có để EF Core ánh xạ đúng tên bảng dưới file cơ sở dữ liệu SQLite
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>().ToTable("Course");
            modelBuilder.Entity<Enrollment>().ToTable("Enrollment");
            modelBuilder.Entity<Student>().ToTable("Student");
        }
    }
}
