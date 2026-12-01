using QuanAoShop.Data;
using QuanAoShop.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o =>
{
    // Không coi string không-null là bắt buộc nhập (chỉ dùng [Required] khi cần)
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    // Chống CSRF cho mọi form POST
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromHours(2);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});

// ADO.NET + các service nghiệp vụ
builder.Services.AddScoped<Db>();
builder.Services.AddScoped<DanhMucService>();
builder.Services.AddScoped<SanPhamService>();
builder.Services.AddScoped<TaiKhoanService>();
builder.Services.AddScoped<DonHangService>();
builder.Services.AddScoped<CartService>();

var app = builder.Build();

// Tạo tài khoản admin mặc định nếu chưa có (admin@quanaoshop.vn / Admin@123)
using (var scope = app.Services.CreateScope())
{
    try
    {
        scope.ServiceProvider.GetRequiredService<TaiKhoanService>().TaoAdminMacDinh();
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Không khởi tạo được tài khoản admin. Kiểm tra chuỗi kết nối và đã chạy script SQL chưa.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Khu quản trị: /Admin, /Admin/SanPhamList, /Admin/DonHangDetail/5 ...
app.MapAreaControllerRoute(
    name: "admin",
    areaName: "Admin",
    pattern: "Admin/{action=Index}/{id?}",
    defaults: new { controller = "Admin" });

// Khu khách hàng (trang bán hàng): /, /SanPham, /Cart, /Order ...
app.MapAreaControllerRoute(
    name: "khachhang",
    areaName: "KhachHang",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
