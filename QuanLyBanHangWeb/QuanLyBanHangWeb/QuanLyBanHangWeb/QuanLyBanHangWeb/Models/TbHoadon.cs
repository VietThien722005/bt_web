using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[Table("tbHOADON")]
public partial class TbHoadon
{
    [Key]
    [Column("MAHOADON")]
    public int Mahoadon { get; set; }

    [Column("MAKHACHHANG", TypeName = "numeric(18, 0)")]
    public decimal? Makhachhang { get; set; }

    [Column("NGAY", TypeName = "datetime")]
    public DateTime? Ngay { get; set; }

    [Column("TONGTIEN", TypeName = "numeric(18, 0)")]
    public decimal? Tongtien { get; set; }

    // DỰ ĐOÁN: Makhachhang1 là mối quan hệ với bảng PARTY.
    [ForeignKey("Makhachhang")]
    [InverseProperty("TbHoadons")]
    public virtual Party? Makhachhang1 { get; set; }

    // DỰ ĐOÁN: MakhachhangNavigation là mối quan hệ với bảng tbKHANHHANG.
    [ForeignKey("Makhachhang")]
    [InverseProperty("TbHoadons")]
    public virtual TbKhanhhang? MakhachhangNavigation { get; set; }

    [InverseProperty("MahoadonNavigation")]
    public virtual ICollection<TbChitiethoadon> TbChitiethoadons { get; set; } = new List<TbChitiethoadon>();
}