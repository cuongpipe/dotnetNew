using ECommerce.Services; // THÊM DÒNG NÀY VÀO ĐÂY ĐỂ HỆ THỐNG TÌM THẤY PRODUCTSERVICE

var builder = WebApplication.CreateBuilder(args);

// đăng ký service ProductService vào hệ thống
// để có thể sử dụng trong các ViewComponent khác nhau.
builder.Services.AddSingleton<ProductService>();


// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
