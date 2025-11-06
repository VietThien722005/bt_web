// Trong Models/OrderViewModel.cs

using System.ComponentModel.DataAnnotations;
using System.Collections.Generic; // Cần thiết cho List
using System.Linq; // Cần thiết cho Sum

namespace QuanLyBanHangWeb.Models
{
    public class OrderViewModel
    {
        // Thông tin Khách hàng (Tối thiểu cần thiết)

        // SỬA: Thêm 'required' modifier. Cảnh báo Nullability sẽ biến mất,
        // và thuộc tính [Required] đảm bảo giá trị phải có.
        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        public required string CustomerName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
        public required string ShippingAddress { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        public required string PhoneNumber { get; set; }

        // SỬA: Email có thể để trống (vì EmailAddress không phải [Required]) hoặc là nullable.
        // Giả sử Email không bắt buộc nhưng nếu nhập thì phải đúng định dạng.
        [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
        public string? Email { get; set; } // Sửa thành string?

        // SỬA: Ghi chú chắc chắn không bắt buộc và có thể rỗng.
        public string? Notes { get; set; } // Sửa thành string?

        // Thông tin Giỏ hàng (được khởi tạo, không có cảnh báo)
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal GrandTotal => CartItems.Sum(i => i.TotalPrice);
    }
}