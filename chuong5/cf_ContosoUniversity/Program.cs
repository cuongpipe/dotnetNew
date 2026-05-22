using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using cf_ContosoUniversity.Data;
using ContosoUniversity.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

//Đăng ký DbContext vào hệ thống. Thêm vào phần builder.Services
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("SchoolContext") ?? throw new InvalidOperationException("Connection string 'SchoolContext' not found.")));


//thêm dòng sau để hiển thị lỗi chi tiết khi có lỗi liên quan đến database
builder.Services.AddDatabaseDeveloperPageExceptionFilter();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else {
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}


//kiểm tra nếu database chưa tồn tại thì tạo mới database và seed dữ liệu
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<SchoolContext>();
    context.Database.EnsureCreated();
    DbInitializer.Initialize(context);
}




app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
