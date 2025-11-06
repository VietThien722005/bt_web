using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHangWeb.Data;
using QuanLyBanHangWeb.Models;

var builder = WebApplication.CreateBuilder(args);

// ========================== 1. Đăng ký dịch vụ ==============================
builder.Services.AddControllersWithViews();

// 1.1 Đăng ký DbContext với connection string
// Thay thế QuanLyBanHangDbContext bằng QuanLyBanHangWebContext
builder.Services.AddDbContext<QuanLyBanHangWebContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// 1.2 Đăng ký dịch vụ Identity (Xác thực + Phân quyền)
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>() // Cho phép tạo vai trò
.AddEntityFrameworkStores<QuanLyBanHangWebContext>();

// 1.3 Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 1.4 Razor Pages (bắt buộc cho Identity UI)
builder.Services.AddRazorPages();

// ============================ 2. Build app ==================================
var app = builder.Build();

// ======================== 3. Seed dữ liệu mặc định ==========================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedRolesAndAdmin.Seed(services);
}

// ===================== 4. Configure HTTP Request Pipeline ===================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();          // Session trước
app.UseAuthentication();   // Sau đó mới tới xác thực
app.UseAuthorization();    // Rồi mới phân quyền

app.MapRazorPages();       // Phải có để chạy Razor UI mặc định

// Tuyến mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// ========================= 5. Seed Role + Admin =============================
public static class SeedRolesAndAdmin
{
    public static async Task Seed(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        // Các role mặc định
        string[] roles = { "Admin", "Customer" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Tạo tài khoản admin mặc định nếu chưa có
        string adminEmail = "admin@quanly.com";
        string adminPassword = "Admin@123";

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            var newAdmin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(newAdmin, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(newAdmin, "Admin");
            }
        }
    }
}
