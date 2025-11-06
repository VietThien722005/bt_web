using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHangWeb.Models;
using Microsoft.AspNetCore.Authorization; // Cần thiết cho [Authorize]

namespace QuanLyBanHangWeb.Controllers
{
    // BẢO VỆ CONTROLLER: Chỉ Admin mới có thể truy cập
    [Authorize(Roles = "Admin")]
    public class CatalogController : Controller
    {
        private readonly QuanLyBanHangDbContext _context;

        public CatalogController(QuanLyBanHangDbContext context)
        {
            _context = context;
        }

        // GET: Catalog (Chỉ Admin thấy trang quản lý danh mục)
        public async Task<IActionResult> Index()
        {
            return View(await _context.TbDanhmucs.ToListAsync());
        }

        // GET: Catalog/Details/5 (Admin có thể xem chi tiết)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbDanhmuc = await _context.TbDanhmucs
                .FirstOrDefaultAsync(m => m.Madanhmuc == id);
            if (tbDanhmuc == null)
            {
                return NotFound();
            }

            return View(tbDanhmuc);
        }

        // GET: Catalog/Create (Chỉ Admin)
        public IActionResult Create()
        {
            return View();
        }

        // POST: Catalog/Create (Chỉ Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Madanhmuc,Tendanhmuc,Danhmuccha,Mota")] TbDanhmuc tbDanhmuc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tbDanhmuc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tbDanhmuc);
        }

        // GET: Catalog/Edit/5 (Chỉ Admin)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbDanhmuc = await _context.TbDanhmucs.FindAsync(id);
            if (tbDanhmuc == null)
            {
                return NotFound();
            }
            return View(tbDanhmuc);
        }

        // POST: Catalog/Edit/5 (Chỉ Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Madanhmuc,Tendanhmuc,Danhmuccha,Mota")] TbDanhmuc tbDanhmuc)
        {
            if (id != tbDanhmuc.Madanhmuc)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tbDanhmuc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TbDanhmucExists(tbDanhmuc.Madanhmuc))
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
            return View(tbDanhmuc);
        }

        // GET: Catalog/Delete/5 (Chỉ Admin)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbDanhmuc = await _context.TbDanhmucs
                .FirstOrDefaultAsync(m => m.Madanhmuc == id);
            if (tbDanhmuc == null)
            {
                return NotFound();
            }

            return View(tbDanhmuc);
        }

        // POST: Catalog/Delete/5 (Chỉ Admin)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tbDanhmuc = await _context.TbDanhmucs.FindAsync(id);
            if (tbDanhmuc != null)
            {
                _context.TbDanhmucs.Remove(tbDanhmuc);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TbDanhmucExists(int id)
        {
            return _context.TbDanhmucs.Any(e => e.Madanhmuc == id);
        }
    }
}