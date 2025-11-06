using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using QuanLyBanHangWeb.Models; // Sử dụng cho OrderViewModel nếu cần

public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;

    public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    // [HttpGet] - Đây là trang hiển thị form đăng nhập tùy chỉnh (Tùy chọn)
    [HttpGet]
    public IActionResult Login(string returnUrl = null)
    {
        // Sử dụng View tùy chỉnh của bạn
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // [HttpPost] - Xử lý việc gửi form đăng nhập và PHÂN QUYỀN
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, string returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        // 1. Cố gắng đăng nhập người dùng
        var result = await _signInManager.PasswordSignInAsync(email, password, isPersistent: false, lockoutOnFailure: false);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(email);

            // 2. PHÂN QUYỀN VÀ CHUYỂN HƯỚNG
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                // Chuyển hướng ADMIN đến trang quản lý sản phẩm hoặc trang Admin Dashboard
                return RedirectToAction("Index", "Product"); // Hoặc trang Admin Dashboard
            }
            else if (await _userManager.IsInRoleAsync(user, "Customer"))
            {
                // Chuyển hướng CUSTOMER đến trang chủ hoặc trang sản phẩm công khai
                return RedirectToAction("Index", "Home");
            }
            else
            {
                // Nếu không có vai trò cụ thể, chuyển hướng đến trang chủ
                return LocalRedirect(returnUrl ?? "/");
            }
        }

        // 3. Xử lý thất bại
        ModelState.AddModelError(string.Empty, "Đăng nhập thất bại. Vui lòng kiểm tra email và mật khẩu.");
        return View();
    }

    // Bạn có thể thêm các Actions khác như Logout, Register ở đây
}