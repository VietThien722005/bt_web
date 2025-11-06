using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using QuanLyBanHangWeb.Models;
using System.IO;

namespace QuanLyBanHangWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductApiController : ControllerBase
    {
        private readonly QuanLyBanHangDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductApiController(QuanLyBanHangDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // =============================================================
        // GET: api/ProductApi (READ: Lấy tất cả sản phẩm)
        // =============================================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _context.TbSanphams.ToListAsync();

            var dtos = products.Select(p => new ProductDto
            {
                Masanpham = p.Masanpham,
                Tensanpham = p.Tensanpham,
                Dongia = p.Dongia,
                Soluong = p.Soluong,
                Hinhanh = p.Hinhanh,
                Mota = p.Mota,
                Madanhmuc = p.Madanhmuc
            }).ToList();

            return Ok(dtos);
        }

        // =============================================================
        // GET: api/ProductApi/5 (READ: Lấy chi tiết sản phẩm)
        // =============================================================
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var dto = await _context.TbSanphams
                .Where(p => p.Masanpham == id)
                .Select(p => new ProductDto
                {
                    Masanpham = p.Masanpham,
                    Tensanpham = p.Tensanpham,
                    Dongia = p.Dongia,
                    Soluong = p.Soluong,
                    Hinhanh = p.Hinhanh,
                    Mota = p.Mota,
                    Madanhmuc = p.Madanhmuc
                })
                .FirstOrDefaultAsync();

            if (dto == null)
                return NotFound();

            return Ok(dto);
        }

        // =============================================================
        // POST: api/ProductApi/upload (CREATE: Thêm mới sản phẩm CÓ upload file)
        // =============================================================
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ProductDto>> PostProductWithImage([FromForm] ProductDto productDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // --- 1. Upload ảnh ---
            if (productDto.PictureFile != null && productDto.PictureFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(productDto.PictureFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await productDto.PictureFile.CopyToAsync(stream);
                }

                productDto.Hinhanh = uniqueFileName;
            }
            else
            {
                productDto.Hinhanh = "default.png";
            }

            // --- 2. Map sang Entity ---
            var tbSanpham = new TbSanpham
            {
                Tensanpham = productDto.Tensanpham,
                Dongia = productDto.Dongia,
                Soluong = productDto.Soluong,
                Hinhanh = productDto.Hinhanh,
                Mota = productDto.Mota,
                Madanhmuc = productDto.Madanhmuc
            };

            _context.TbSanphams.Add(tbSanpham);
            await _context.SaveChangesAsync();

            productDto.Masanpham = tbSanpham.Masanpham;

            return CreatedAtAction(nameof(GetProduct), new { id = productDto.Masanpham }, productDto);
        }

        // =============================================================
        // POST: api/ProductApi (CREATE: Thêm mới sản phẩm CHỈ JSON)
        // =============================================================
        [HttpPost]
        public async Task<ActionResult<ProductDto>> PostProduct([FromBody] ProductJsonDto productDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var tbSanpham = new TbSanpham
            {
                Tensanpham = productDto.Tensanpham,
                Dongia = productDto.Dongia,
                Soluong = productDto.Soluong,
                Hinhanh = productDto.Hinhanh ?? "default.png",
                Mota = productDto.Mota,
                Madanhmuc = productDto.Madanhmuc
            };

            _context.TbSanphams.Add(tbSanpham);
            await _context.SaveChangesAsync();

            var result = new ProductDto
            {
                Masanpham = tbSanpham.Masanpham,
                Tensanpham = tbSanpham.Tensanpham,
                Dongia = tbSanpham.Dongia,
                Soluong = tbSanpham.Soluong,
                Hinhanh = tbSanpham.Hinhanh,
                Mota = tbSanpham.Mota,
                Madanhmuc = tbSanpham.Madanhmuc
            };

            return CreatedAtAction(nameof(GetProduct), new { id = result.Masanpham }, result);
        }

        // =============================================================
        // PUT: api/ProductApi/5 (UPDATE)
        // =============================================================
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, [FromBody] ProductJsonDto productDto)
        {
            var tbSanpham = await _context.TbSanphams.FindAsync(id);
            if (tbSanpham == null)
                return NotFound();

            tbSanpham.Tensanpham = productDto.Tensanpham;
            tbSanpham.Dongia = productDto.Dongia;
            tbSanpham.Soluong = productDto.Soluong;
            tbSanpham.Hinhanh = productDto.Hinhanh ?? tbSanpham.Hinhanh;
            tbSanpham.Mota = productDto.Mota;
            tbSanpham.Madanhmuc = productDto.Madanhmuc;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // =============================================================
        // DELETE: api/ProductApi/5 (DELETE)
        // =============================================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var tbSanpham = await _context.TbSanphams.FindAsync(id);
            if (tbSanpham == null)
                return NotFound();

            _context.TbSanphams.Remove(tbSanpham);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // =============================================================
        // HÀM KIỂM TRA TỒN TẠI
        // =============================================================
        private bool ProductExists(int id)
        {
            return _context.TbSanphams.Any(e => e.Masanpham == id);
        }
    }
}
