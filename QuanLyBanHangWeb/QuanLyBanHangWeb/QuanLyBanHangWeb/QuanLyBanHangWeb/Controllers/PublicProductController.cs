using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHangWeb.Models; // Cần thiết để truy cập các lớp Model và DbContext

namespace QuanLyBanHangWeb.Controllers
{
    // KHÔNG có [Authorize] ở đây, nên mọi người đều có thể truy cập.
    public class PublicProductController : Controller
    {
        private readonly QuanLyBanHangDbContext _context;

        // Dependency Injection cho DbContext
        public PublicProductController(QuanLyBanHangDbContext context)
        {
            _context = context;
        }

        // GET: PublicProduct (Hiển thị danh sách sản phẩm công khai)
        // Đây là bản sao của logic Index từ ProductController cũ, nhưng không bị bảo vệ.
        public async Task<IActionResult> Index(int? id, decimal? donGiaMin, decimal? donGiaMax)
        {
            // Bắt đầu truy vấn và Include Navigation Property MadanhmucNavigation
            var products = _context.TbSanphams.Include(t => t.MadanhmucNavigation).AsQueryable();

            // 1. Lọc theo Danh mục (Catalog ID)
            if (id.HasValue)
            {
                products = products.Where(p => p.Madanhmuc == id.Value);
                ViewData["CatalogId"] = id.Value;
            }

            // 2. Lọc theo Đơn giá Min
            if (donGiaMin.HasValue)
            {
                products = products.Where(p => p.Dongia >= donGiaMin.Value);
                ViewData["DonGiaMin"] = donGiaMin.Value;
            }

            // 3. Lọc theo Đơn giá Max
            if (donGiaMax.HasValue)
            {
                products = products.Where(p => p.Dongia <= donGiaMax.Value);
                ViewData["DonGiaMax"] = donGiaMax.Value;
            }

            // Thực thi truy vấn và trả về kết quả
            return View(await products.ToListAsync());
        }

        // GET: PublicProduct/Details/5 (Xem chi tiết sản phẩm công khai)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbSanpham = await _context.TbSanphams
                .Include(t => t.MadanhmucNavigation)
                .FirstOrDefaultAsync(m => m.Masanpham == id);
            if (tbSanpham == null)
            {
                return NotFound();
            }

            return View(tbSanpham);
        }
    }
}