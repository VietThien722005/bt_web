using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHangWeb.Models;

[Table("tbDANHMUC")]
public partial class TbDanhmuc
{
    [Key]
    [Column("MADANHMUC")]
    public int Madanhmuc { get; set; }

    [Column("TENDANHMUC")]
    [StringLength(200)]
    public string? Tendanhmuc { get; set; }

    [Column("DANHMUCCHA")]
    public int? Danhmuccha { get; set; }

    [Column("MOTA")]
    [StringLength(200)]
    public string? Mota { get; set; }

    [InverseProperty("MadanhmucNavigation")]
    public virtual ICollection<TbSanpham> TbSanphams { get; set; } = new List<TbSanpham>();
}
