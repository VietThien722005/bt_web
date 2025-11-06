using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[Table("tbCHITIETHOADON")]
public partial class TbChitiethoadon
{
    [Key]
    [Column("MACHITIET")]
    public int Machitiet { get; set; }

    [Column("MASANPHAM")]
    public int? Masanpham { get; set; }

    [Column("SOLUONG", TypeName = "numeric(18, 0)")]
    public decimal? Soluong { get; set; }

    [Column("DONGIA", TypeName = "numeric(18, 0)")]
    public decimal? Dongia { get; set; }

    [Column("MAHOADON")]
    public int? Mahoadon { get; set; }

    [ForeignKey("Mahoadon")]
    [InverseProperty("TbChitiethoadons")]
    public virtual TbHoadon? MahoadonNavigation { get; set; }

    [ForeignKey("Masanpham")]
    [InverseProperty("TbChitiethoadons")]
    public virtual TbSanpham? MasanphamNavigation { get; set; }
}
