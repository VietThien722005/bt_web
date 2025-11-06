using Microsoft.AspNetCore.Http;

namespace QuanLyBanHangWeb.Models
{
    public class ProductDto
    {
        public int Masanpham { get; set; }
        public string? Tensanpham { get; set; }
        public decimal? Dongia { get; set; }
        public decimal? Soluong { get; set; }
        public string? Hinhanh { get; set; }
        public string? Mota { get; set; }
        public int? Madanhmuc { get; set; }

        // Thuộc tính riêng cho upload ảnh
        public IFormFile? PictureFile { get; set; }
    }
}
