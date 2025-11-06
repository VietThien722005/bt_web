using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[Table("tbKHANHHANG")]
public partial class TbKhanhhang
{
    [Key]
    [Column("MAKHACHHANG", TypeName = "numeric(18, 0)")] // <--- ĐÃ SỬA: Định nghĩa rõ ràng numeric(18, 0)
    public decimal Makhachhang { get; set; }

    [Column("HOTEN")]
    [StringLength(50)]
    public string? Hoten { get; set; }

    [Column("NGAYSINH")]
    public DateOnly? Ngaysinh { get; set; }

    [Column("GIOITINH")]
    [StringLength(6)]
    public string? Gioitinh { get; set; }

    [Column("EMAIL")]
    [StringLength(10)]
    public string? Email { get; set; }

    [Column("DIACHI")]
    [StringLength(200)]
    public string? Diachi { get; set; }

    [Column("TAIKHOAN")]
    [StringLength(50)]
    public string? Taikhoan { get; set; }

    [Column("MATKHAU")]
    [StringLength(50)]
    public string? Matkhau { get; set; }

    [InverseProperty("MakhachhangNavigation")]
    public virtual ICollection<TbHoadon> TbHoadons { get; set; } = new List<TbHoadon>();
}