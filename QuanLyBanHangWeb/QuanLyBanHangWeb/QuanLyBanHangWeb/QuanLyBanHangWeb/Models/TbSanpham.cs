using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http; // Cho IFormFile

namespace QuanLyBanHangWeb.Models;

[Table("tbSANPHAM")]
public partial class TbSanpham
{
    [Key]
    [Column("MASANPHAM")]
    public int Masanpham { get; set; }

    [Column("TENSANPHAM")]
    [StringLength(200)]
    public string? Tensanpham { get; set; } // Giữ nullable vì không bắt buộc

    [Column("DONGIA", TypeName = "numeric(18, 0)")]
    public decimal? Dongia { get; set; }

    [Column("SOLUONG", TypeName = "numeric(18, 0)")]
    public decimal? Soluong { get; set; }

    [Column("HINHANH")]
    [StringLength(50)]
    public string? Hinhanh { get; set; } // Giữ nullable để xử lý default.png

    [Column("MOTA")]
    public string? Mota { get; set; }

    [Column("MADANHMUC")]
    public int? Madanhmuc { get; set; }

    [NotMapped]
    public IFormFile? PictureFile { get; set; }

    [ForeignKey("Madanhmuc")]
    [InverseProperty("TbSanphams")]
    public virtual TbDanhmuc? MadanhmucNavigation { get; set; }

    [InverseProperty("MasanphamNavigation")]
    public virtual ICollection<TbChitiethoadon> TbChitiethoadons { get; set; } = new List<TbChitiethoadon>();
}