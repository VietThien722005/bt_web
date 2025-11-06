using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHangWeb.Models;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using Microsoft.AspNetCore.Authorization; // Đã thêm: Cho phân quyền

namespace QuanLyBanHangWeb.Controllers
{
    // BẢO VỆ: Chỉ cho phép người dùng có vai trò "Admin" truy cập Controller này
    [Authorize(Roles = "Admin")]
    public class AdminProductController : Controller
    {
        private readonly QuanLyBanHangDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        // Constructor: Inject DbContext và IWebHostEnvironment
        public AdminProductController(QuanLyBanHangDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Product (Trang quản trị sản phẩm)
        public async Task<IActionResult> Index(int? id, decimal? donGiaMin, decimal? donGiaMax)
        {
            var products = _context.TbSanphams.Include(t => t.MadanhmucNavigation).AsQueryable();

            if (id.HasValue)
            {
                products = products.Where(p => p.Madanhmuc == id.Value);
                ViewData["CatalogId"] = id.Value;
            }

            if (donGiaMin.HasValue)
            {
                products = products.Where(p => p.Dongia >= donGiaMin.Value);
                ViewData["DonGiaMin"] = donGiaMin.Value;
            }

            if (donGiaMax.HasValue)
            {
                products = products.Where(p => p.Dongia <= donGiaMax.Value);
                ViewData["DonGiaMax"] = donGiaMax.Value;
            }

            return View(await products.ToListAsync());
        }

        // GET: Product/Details/5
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

        // GET: Product/Create
        public IActionResult Create()
        {
            ViewData["Madanhmuc"] = new SelectList(_context.TbDanhmucs, "Madanhmuc", "Tendanhmuc");
            return View(new TbSanpham());
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Masanpham,Tensanpham,Dongia,Soluong,Hinhanh,Mota,Madanhmuc,PictureFile")] TbSanpham tbSanpham)
        {
            ModelState.Remove("Hinhanh");

            if (ModelState.IsValid)
            {
                if (tbSanpham.PictureFile != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + tbSanpham.PictureFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await tbSanpham.PictureFile.CopyToAsync(fileStream);
                    }

                    tbSanpham.Hinhanh = uniqueFileName;
                }
                else
                {
                    tbSanpham.Hinhanh = "default.png";
                }

                _context.Add(tbSanpham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Madanhmuc"] = new SelectList(_context.TbDanhmucs, "Madanhmuc", "Tendanhmuc", tbSanpham.Madanhmuc);
            return View(tbSanpham);
        }

        // GET: Product/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbSanpham = await _context.TbSanphams.FindAsync(id);
            if (tbSanpham == null)
            {
                return NotFound();
            }
            ViewData["Madanhmuc"] = new SelectList(_context.TbDanhmucs, "Madanhmuc", "Tendanhmuc", tbSanpham.Madanhmuc);
            return View(tbSanpham);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Masanpham,Tensanpham,Dongia,Soluong,Hinhanh,Mota,Madanhmuc,PictureFile")] TbSanpham tbSanpham)
        {
            if (id != tbSanpham.Masanpham)
            {
                return NotFound();
            }

            var productToUpdate = await _context.TbSanphams.AsNoTracking().FirstOrDefaultAsync(p => p.Masanpham == id);
            // Sửa lỗi Nullability: oldFileName là string?
            string? oldFileName = productToUpdate?.Hinhanh;

            ModelState.Remove("Hinhanh");

            if (ModelState.IsValid)
            {
                try
                {
                    if (tbSanpham.PictureFile != null)
                    {
                        // Xử lý XÓA file cũ (Chỉ xóa nếu tên file cũ không null và không phải là default)
                        if (!string.IsNullOrEmpty(oldFileName) && oldFileName != "default.png")
                        {
                            string oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", oldFileName);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        // Xử lý LƯU file mới
                        string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + tbSanpham.PictureFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await tbSanpham.PictureFile.CopyToAsync(fileStream);
                        }

                        tbSanpham.Hinhanh = uniqueFileName;
                    }
                    else
                    {
                        // Giữ lại tên file cũ nếu không upload file mới (oldFileName có thể là null, sử dụng ! để xác nhận)
                        // Giả định tbSanpham.Hinhanh là non-nullable trong model
                        tbSanpham.Hinhanh = oldFileName!;
                    }

                    _context.Update(tbSanpham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TbSanphamExists(tbSanpham.Masanpham))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Madanhmuc"] = new SelectList(_context.TbDanhmucs, "Madanhmuc", "Tendanhmuc", tbSanpham.Madanhmuc);
            return View(tbSanpham);
        }

        // GET: Product/Delete/5
        public async Task<IActionResult> Delete(int? id)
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

        // Trong AdminProductController.cs (Phương thức DeleteConfirmed)

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tbSanpham = await _context.TbSanphams.FindAsync(id);

            if (tbSanpham != null)
            {
                // <<< PHẦN SỬA ĐỔI QUAN TRỌNG >>>
                // 1. Kiểm tra xem Sản phẩm có bị ràng buộc bởi bất kỳ chi tiết hóa đơn nào không.
                bool isReferenced = await _context.TbChitiethoadons
                                                .AnyAsync(ct => ct.Masanpham == id);

                if (isReferenced)
                {
                    // Nếu có tham chiếu, KHÔNG cho phép xóa và hiển thị lỗi.
                    TempData["ErrorMessage"] = "Không thể xóa sản phẩm này vì nó đã được sử dụng trong các hóa đơn.";
                    // Chuyển hướng về trang Index
                    return RedirectToAction(nameof(Index));
                }

                // 2. Nếu không có tham chiếu, tiến hành xóa:

                // Xóa tệp hình ảnh khỏi máy chủ (Giữ logic cũ)
                if (!string.IsNullOrEmpty(tbSanpham.Hinhanh) && tbSanpham.Hinhanh != "default.png")
                {
                    // Logic xóa file giữ nguyên...
                    try
                    {
                        string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", tbSanpham.Hinhanh!);
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }
                    catch (IOException) { /* Ghi log nếu xóa file thất bại */ }
                }

                // Xóa bản ghi khỏi database
                _context.TbSanphams.Remove(tbSanpham);
                await _context.SaveChangesAsync();
            }

            // Nếu sản phẩm không tồn tại, vẫn chuyển hướng về Index
            return RedirectToAction(nameof(Index));
        }

        private bool TbSanphamExists(int id)
        {
            return _context.TbSanphams.Any(e => e.Masanpham == id);
        }
    }
}