using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using QuanLyBanHangWeb.Models;

namespace QuanLyBanHangWeb.Controllers
{
    // Chỉ cho phép Admin truy cập chức năng quản lý hóa đơn
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly QuanLyBanHangDbContext _context;

        public OrderController(QuanLyBanHangDbContext context)
        {
            _context = context;
        }

        // GET: Order (Hiển thị danh sách tất cả các hóa đơn)
        public async Task<IActionResult> Index()
        {
            var hoadons = await _context.TbHoadons
                // Bao gồm thông tin Khách hàng (nếu có)
                .Include(h => h.MakhachhangNavigation)
                .ToListAsync();

            return View(hoadons);
        }

        // GET: Order/Details/5 (Xem chi tiết một hóa đơn)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hoaDon = await _context.TbHoadons
                .Include(h => h.MakhachhangNavigation)
                .FirstOrDefaultAsync(m => m.Mahoadon == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            // Lấy chi tiết các sản phẩm trong hóa đơn đó
            var chiTiet = await _context.TbChitiethoadons
                .Where(ct => ct.Mahoadon == id)
                .Include(ct => ct.MasanphamNavigation) // Bao gồm thông tin Sản phẩm
                .ToListAsync();

            ViewData["ChiTietHoadon"] = chiTiet;

            return View(hoaDon);
        }

        // Trong OrderController.cs

        // ... (các phương thức Index và Details giữ nguyên) ...

        // GET: Order/Delete/5 (Hiển thị trang xác nhận xóa)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hoaDon = await _context.TbHoadons
                .FirstOrDefaultAsync(m => m.Mahoadon == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            return View(hoaDon);
        }

        // POST: Order/Delete/5 (Xử lý xóa)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // 1. Xóa tất cả Chi tiết Hóa đơn liên quan trước
            var chiTiet = await _context.TbChitiethoadons.Where(ct => ct.Mahoadon == id).ToListAsync();

            // Kiểm tra xem chi tiết có tồn tại không
            if (chiTiet.Any())
            {
                _context.TbChitiethoadons.RemoveRange(chiTiet);
            }

            // 2. Tìm và Xóa bản ghi Hóa đơn chính
            var hoaDon = await _context.TbHoadons.FindAsync(id);

            if (hoaDon != null)
            {
                _context.TbHoadons.Remove(hoaDon);
            }

            // 3. Lưu thay đổi vào Database
            await _context.SaveChangesAsync();

            // Chuyển hướng về trang danh sách
            return RedirectToAction(nameof(Index));
        }
    }
}