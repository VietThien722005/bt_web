using Microsoft.AspNetCore.Mvc;
using QuanLyBanHangWeb.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;

namespace QuanLyBanHangWeb.Controllers
{
    public class CartController : Controller
    {
        private readonly QuanLyBanHangDbContext _context;
        private const string CartSessionKey = "GioHangSession";

        public CartController(QuanLyBanHangDbContext context)
        {
            _context = context;
        }

        // Action chính hiển thị Giỏ hàng
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            return View(cart);
        }

        // Action thêm sản phẩm vào giỏ hàng
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _context.TbSanphams.FindAsync(productId);
            if (product == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();

            var cartItem = cart.FirstOrDefault(item => item.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                // Khởi tạo các thuộc tính 'required' với null-coalescing an toàn
                cart.Add(new CartItem
                {
                    ProductId = product.Masanpham,
                    ProductName = product.Tensanpham ?? "Sản phẩm không tên",
                    UnitPrice = product.Dongia.GetValueOrDefault(),
                    Quantity = quantity,
                    Image = product.Hinhanh ?? "default.png"
                });
            }

            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);

            return RedirectToAction(nameof(Index));
        }

        // Action xóa sản phẩm khỏi giỏ hàng
        public IActionResult Remove(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey);
            if (cart != null)
            {
                var itemToRemove = cart.FirstOrDefault(item => item.ProductId == id);
                if (itemToRemove != null)
                {
                    cart.Remove(itemToRemove);
                    HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // Tùy chọn: Action cập nhật số lượng
        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int newQuantity)
        {
            if (newQuantity <= 0)
            {
                return RedirectToAction(nameof(Remove), new { id = productId });
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey);
            if (cart != null)
            {
                var itemToUpdate = cart.FirstOrDefault(item => item.ProductId == productId);
                if (itemToUpdate != null)
                {
                    itemToUpdate.Quantity = newQuantity;
                    HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Cart/Checkout (Hiển thị Form Thanh toán)
        [Authorize]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey);

            // Tối ưu hóa: Thay thế !cart.Any() bằng Count == 0
            if (cart == null || cart.Count == 0)
            {
                TempData["Message"] = "Giỏ hàng trống, không thể thanh toán.";
                return RedirectToAction(nameof(Index));
            }

            // Khởi tạo các thuộc tính 'required'
            var viewModel = new OrderViewModel
            {
                CartItems = cart,
                CustomerName = "",
                ShippingAddress = "",
                PhoneNumber = ""
            };

            return View(viewModel);
        }

        // POST: Cart/Checkout (Xử lý Đơn hàng và Lưu DB)
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(OrderViewModel viewModel)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey);

            // Tối ưu hóa: Thay thế !cart.Any() bằng Count == 0
            if (cart == null || cart.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Giỏ hàng trống. Vui lòng thêm sản phẩm.");
            }

            viewModel.CartItems = cart ?? new List<CartItem>();

            // Tối ưu hóa: Thay thế !cart.Any() bằng Count == 0
            if (!ModelState.IsValid || cart == null || cart.Count == 0)
            {
                return View(viewModel);
            }

            // 2. Lưu Hóa đơn (tbHOADON)

            // SỬA ĐỔI HIỆU SUẤT: Thay thế CountAsync() > 0 bằng AnyAsync()
            var maxMaHoaDon = await _context.TbHoadons.AnyAsync() ? await _context.TbHoadons.MaxAsync(h => h.Mahoadon) : 0;
            var newMaHoaDon = maxMaHoaDon + 1;

            var hoaDon = new TbHoadon
            {
                Mahoadon = newMaHoaDon,
                Ngay = DateTime.Now,
                Tongtien = viewModel.GrandTotal
            };

            _context.TbHoadons.Add(hoaDon);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Lỗi khi lưu Hóa đơn: " + ex.Message);
                return View(viewModel);
            }

            // 3. Lưu Chi tiết Hóa đơn (tbCHITIETHOADON)
            foreach (var item in cart)
            {
                var chiTiet = new TbChitiethoadon
                {
                    Mahoadon = newMaHoaDon,
                    Masanpham = item.ProductId,
                    Soluong = (decimal)item.Quantity,
                    Dongia = item.UnitPrice
                };
                _context.TbChitiethoadons.Add(chiTiet);

                // Cập nhật số lượng kho
                var sp = await _context.TbSanphams.FindAsync(item.ProductId);
                // Cảnh báo: sp.Soluong là nullable, nên kiểm tra HasValue là đúng
                if (sp != null && sp.Soluong.HasValue)
                {
                    sp.Soluong -= item.Quantity;
                }
            }
            await _context.SaveChangesAsync();

            // 4. Hoàn tất và Xóa Session Giỏ hàng
            HttpContext.Session.Remove(CartSessionKey);

            return RedirectToAction("OrderConfirmation", new { orderId = newMaHoaDon });
        }

        // Action đơn giản để hiển thị thông báo thành công
        public IActionResult OrderConfirmation(int orderId)
        {
            ViewData["OrderId"] = orderId;
            return View();
        }
    }
}