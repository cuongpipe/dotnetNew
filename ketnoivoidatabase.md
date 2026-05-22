
@@ database fisrt

### Cài đặt Entity Framework Core Packages

dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools


### lệnh sinh ra models và dbcontext
dotnet ef dbcontext scaffold "Server=DESKTOP-ME6MPTN;Database=ContosoUniversity_dbfirst;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o Models

##### Sinh Razor Pages CRUD

# Cài scaffolding tool
Trong VS Code, mở Terminal, chạy lệnh:
```
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
```
Cài tool:
dotnet tool install -g dotnet-aspnet-codegenerator

# Sinh các trang CRUD cho Student (lưu trong Pages/Students):

dotnet aspnet-codegenerator razorpage -m Student -dc ContosoUniversityContext -udl -outDir Pages/Students --referenceScriptLibraries

# Sinh CRUD cho Course và Enrollment
dotnet aspnet-codegenerator razorpage -m Course -dc ContosoUniversityContext -udl -outDir Pages/Courses --referenceScriptLibraries

dotnet aspnet-codegenerator razorpage -m Enrollment -dc ContosoUniversityContext -udl -outDir Pages/Enrollments --referenceScriptLibraries


### Thêm menu điều hướng

Mở:
Pages/Shared/_Layout.cshtml
Thêm:
<li class="nav-item">
    <a class="nav-link text-dark" asp-page="/Students/Index">
    Students
    </a>
</li>
<li class="nav-item">
    <a class="nav-link text-dark" asp-page="/Courses/Index">
    Courses
    </a>
</li>
<li class="nav-item">
    <a class="nav-link text-dark" asp-page="/Enrollments/Index">
    Enrollments
    </a>
</li>





###### CODE FIRST


@@@ SQL LITE

### cài các NuGet packages
dotnet add package Microsoft.EntityFrameworkCore.SQLite
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
dotnet add package Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore

### cài scaffolding tool
dotnet tool install --global dotnet-aspnet-codegenerator


### dùng scaffold sinh các pages curd

# student
dotnet aspnet-codegenerator razorpage -m Student -dc cf_ContosoUniversity.Data.SchoolContext -udl -outDir Pages\Students --referenceScriptLibraries -dbProvider sqlite

 -   sau khi chạy lệnh này: 
    +   tool sẽ tự động tạo Pages/Students
    +   thêm SchoolContext.cs
    +   thêm context vô file program.cs
    +  thêm connection string vô appsetting.json


# course
dotnet aspnet-codegenerator razorpage -m Course -dc cf_ContosoUniversity.Data.SchoolContext -udl -outDir Pages\Courses --referenceScriptLibraries -dbProvider sqlite

# enrollment
dotnet aspnet-codegenerator razorpage -m Enrollment -dc cf_ContosoUniversity.Data.SchoolContext -udl -outDir Pages\Enrollments --referenceScriptLibraries -dbProvider sqlite


### connection string trong appsetting.json
 thành 

  "ConnectionStrings": {
    "SchoolContext": "Data Source=CU.db"
  }

### sửa schoolcontext: 

thêm 
    public DbSet<Student> Students { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }
    public DbSet<Course> Courses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>().ToTable("Course");
        modelBuilder.Entity<Enrollment>().ToTable("Enrollment");
        modelBuilder.Entity<Student>().ToTable("Student");
    }


@@@ SQL Server

# cài package cho sql server , entity frameword
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
dotnet add package Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore

# lệnh scaffold sinh 
- student
dotnet aspnet-codegenerator razorpage -m Student -dc ContosoUniversity.Data.SchoolContext -udl -outDir Pages/Students --referenceScriptLibraries -dbProvider sqlserver

- course

dotnet aspnet-codegenerator razorpage -m Course -dc ContosoUniversity.Data.SchoolContext -udl -outDir Pages/Courses --referenceScriptLibraries -dbProvider sqlserver

-Enrollment



dotnet aspnet-codegenerator razorpage -m Enrollment -dc ContosoUniversity.Data.SchoolContext -udl -outDir Pages/Enrollments --referenceScriptLibraries -dbProvider sqlserver

# tạo Migration
dotnet ef migrations add InitialCreate

# xoá migration cũ
dotnet ef migrations remove

#  Đẩy cấu hình xuống SQL Server để tạo Database
dotnet ef database update

